module Glutinum.Converter.Reader.ExportDeclaration

open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types
open TypeScript
open Fable.Core.JsInterop
open Glutinum.Converter.Reader.Utils

let private readReExport
    (reader: ITypeScriptReader)
    (packageContext: PackageContext)
    (currentFile: string)
    (exportedName: string)
    (symbol: Ts.Symbol)
    : GlueType list
    =
    match resolveAlias reader.checker symbol with
    | None -> []
    | Some target ->
        match target.declarations with
        | Some declarations when declarations.Count > 0 ->
            let declarationFile =
                declarations.[0].getSourceFile().fileName |> String.normalizePath

            if declarationFile = currentFile || packageContext.IsExternal declarationFile then
                []
            else
                declarations
                |> Seq.toList
                |> List.collect (fun declaration ->
                    let declarationToRead: Ts.Node option =
                        match declaration.kind with
                        | Ts.SyntaxKind.InterfaceDeclaration
                        | Ts.SyntaxKind.TypeAliasDeclaration
                        | Ts.SyntaxKind.EnumDeclaration
                        | Ts.SyntaxKind.ClassDeclaration
                        | Ts.SyntaxKind.FunctionDeclaration -> Some(declaration :> Ts.Node)
                        | Ts.SyntaxKind.VariableDeclaration ->
                            // VariableDeclaration -> VariableDeclarationList -> VariableStatement
                            Some(declaration.parent.parent)
                        | _ -> None

                    match declarationToRead with
                    | None -> []
                    | Some declaration ->
                        reader.ReadStatement declaration
                        |> List.map (fun read ->
                            ({
                                Name = exportedName
                                Declaration = read
                                ModulePath = modulePathForDeclaration packageContext declaration
                            }
                            : GlueReExport)
                            |> GlueType.ReExport
                        )
                )
                // Merged interfaces are declared several times, one alias is enough
                |> List.fold
                    (fun (kept, hasInterface) glueType ->
                        match glueType with
                        | GlueType.ReExport { Declaration = GlueType.Interface _ } when
                            hasInterface
                            ->
                            kept, true
                        | GlueType.ReExport { Declaration = GlueType.Interface _ } ->
                            glueType :: kept, true
                        | _ -> glueType :: kept, hasInterface
                    )
                    ([], false)
                |> fst
                |> List.rev
        | _ -> []

let private reExportAs (exportedName: string) (declaration: GlueType) : GlueType =
    let declaration =
        match declaration with
        | GlueType.ExportDefault inner -> inner
        | declaration -> declaration

    match declaration with
    | GlueType.FunctionDeclaration info ->
        GlueType.FunctionDeclaration { info with Name = exportedName }
    | GlueType.Variable info -> GlueType.Variable { info with Name = exportedName }
    | GlueType.ClassDeclaration info ->
        ({
            Name = exportedName
            Declaration = GlueType.ClassDeclaration { info with IsExported = true }
            ModulePath = []
        }
        : GlueReExport)
        |> GlueType.ReExport
    | declaration ->
        ({
            Name = exportedName
            Declaration = declaration
            ModulePath = []
        }
        : GlueReExport)
        |> GlueType.ReExport

let private readLocalRenamedExport
    (reader: ITypeScriptReader)
    (specifier: Ts.ExportSpecifier)
    : GlueType list
    =
    let exportedName = moduleExportNameText specifier.name
    let currentFile = specifier.getSourceFile ()

    let declarations =
        match specifier.propertyName with
        | Some _ when exportedName <> "default" ->
            reader.checker.getExportSpecifierLocalTargetSymbol specifier
            |> Option.bind (fun symbol -> symbol.declarations)
            |> Option.map Seq.toList
            |> Option.defaultValue []
            |> List.filter (fun declaration ->
                obj.ReferenceEquals(declaration.getSourceFile (), currentFile)
            )
        | _ -> []

    let functions =
        declarations
        |> List.filter (fun declaration -> declaration.kind = Ts.SyntaxKind.FunctionDeclaration)

    match functions, declarations with
    | first :: _, _ ->
        let localName = identifierText !!specifier.propertyName.Value

        if exportedDeclarationName first localName = exportedName then
            []
        else
            functions
            |> List.collect (fun declaration -> reader.ReadStatement declaration)
            |> List.map (reExportAs exportedName)
    | [], first :: _ ->
        match first.kind with
        | Ts.SyntaxKind.InterfaceDeclaration
        | Ts.SyntaxKind.TypeAliasDeclaration
        | Ts.SyntaxKind.EnumDeclaration -> [ reExportAs exportedName (reader.ReadNode first) ]
        | Ts.SyntaxKind.ClassDeclaration ->
            let localName = identifierText !!specifier.propertyName.Value

            match reader.ReadNode first with
            | GlueType.ClassDeclaration info when info.Name = exportedName ->
                ({
                    Documentation = []
                    FullName = info.FullName
                    Name = info.Name
                    Type = GlueType.Discard
                    TypeParameters = info.TypeParameters
                }
                : GlueTypeAliasDeclaration)
                |> GlueType.TypeAliasDeclaration
                |> reExportAs localName
                |> List.singleton
            | declaration -> [ reExportAs exportedName declaration ]
        | Ts.SyntaxKind.VariableDeclaration ->
            let statement = first.parent.parent
            let localName = identifierText !!specifier.propertyName.Value

            if exportedAlias statement localName = Some exportedName then
                []
            else
                [ reExportAs exportedName (reader.ReadNode statement) ]
        | _ -> []
    | [], [] -> []

let private readLocalRenamedExports
    (reader: ITypeScriptReader)
    (exportDeclaration: Ts.ExportDeclaration)
    : GlueType list
    =
    match exportDeclaration.moduleSpecifier, exportDeclaration.exportClause with
    | None, Some exportClause when
        exportClause?kind = Ts.SyntaxKind.NamedExports
        && exportDeclaration.parent?kind = Ts.SyntaxKind.SourceFile
        ->
        let namedExports: Ts.NamedExports = !!exportClause

        namedExports.elements
        |> Seq.toList
        |> List.collect (readLocalRenamedExport reader)
    | _ -> []

let readExportDeclaration
    (reader: ITypeScriptReader)
    (exportDeclaration: Ts.ExportDeclaration)
    : GlueType list
    =
    match reader.PackageContext with
    | None ->
        // Only package mode knows the module the declaration of another file lands in
        match exportDeclaration.moduleSpecifier with
        | Some _ ->
            let warning =
                "A re-export from another file is only resolved when generating a package, run `glue <package>` instead of a single declaration file"

            if not (reader.Warnings.Contains warning) then
                reader.Warnings.Add warning
        | None -> ()

        readLocalRenamedExports reader exportDeclaration
    | Some packageContext ->
        let checker = reader.checker

        let currentFile = exportDeclaration.getSourceFile().fileName |> String.normalizePath

        match exportDeclaration.exportClause with
        // export * from "./file"
        | None ->
            match exportDeclaration.moduleSpecifier with
            | None -> []
            | Some moduleSpecifier ->
                match checker.getSymbolAtLocation moduleSpecifier with
                | None -> []
                | Some moduleSymbol ->
                    checker.getExportsOfModule moduleSymbol
                    |> Seq.toList
                    |> List.filter (fun symbol -> symbol.name <> "default")
                    |> List.collect (fun symbol ->
                        readReExport reader packageContext currentFile symbol.name symbol
                    )

        | Some exportClause ->
            match exportClause?kind with
            // export { a, b as c } [from "./file"]
            | Ts.SyntaxKind.NamedExports ->
                let namedExports: Ts.NamedExports = !!exportClause

                namedExports.elements
                |> Seq.toList
                |> List.collect (fun specifier ->
                    let exportedName: string = specifier.name?text

                    match checker.getExportSpecifierLocalTargetSymbol specifier with
                    | None -> []
                    | Some symbol ->
                        readReExport reader packageContext currentFile exportedName symbol
                )
                |> fun reExports -> reExports @ readLocalRenamedExports reader exportDeclaration

            // export * as ns from "./file" is not supported yet
            | _ -> []
