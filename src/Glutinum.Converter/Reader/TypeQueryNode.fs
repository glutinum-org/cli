module Glutinum.Converter.Reader.TypeQueryNode

open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types
open TypeScript
open Fable.Core.JsInterop
open Glutinum.Converter.Reader.Utils
open FsToolkit.ErrorHandling

let readTypeQueryNode (reader: ITypeScriptReader) (typeQueryNode: Ts.TypeQueryNode) =

    let checker = reader.checker
    let typ = checker.getTypeAtLocation !!typeQueryNode.exprName

    match typ.flags with
    | HasTypeFlags Ts.TypeFlags.Object ->
        // This is safe as both cases have a `kind` field
        let exprNameKind: Ts.SyntaxKind = typeQueryNode.exprName?kind

        match typ.getSymbol (), exprNameKind with
        | None, Ts.SyntaxKind.Identifier ->

            let exprName: Ts.Identifier = !!typeQueryNode.exprName

            result {
                let! aliasSymbol =
                    checker.getSymbolAtLocation exprName
                    |> Result.requireSome (
                        Report.readerError (
                            "type node (TypeQuery)",
                            "Missing symbol",
                            typeQueryNode
                        )
                    )

                let! declarations =
                    aliasSymbol.declarations
                    |> Result.requireSome (
                        Report.readerError (
                            "type node (TypeQuery)",
                            "Missing declarations",
                            typeQueryNode
                        )
                    )

                let! declaration =
                    if declarations.Count <> 1 then
                        Report.readerError (
                            "type node (TypeQuery)",
                            "Expected exactly one declaration",
                            typeQueryNode
                        )
                        |> Error

                    else
                        Ok(declarations.[0])

                let! variableDeclaration =
                    match declaration.kind with
                    | Ts.SyntaxKind.VariableDeclaration ->
                        Ok(declaration :?> Ts.VariableDeclaration)

                    | unsupported ->
                        Report.readerError (
                            "type node (TypeQuery)",
                            $"Unsupported declaration kind {unsupported.Name}",
                            typeQueryNode
                        )
                        |> Error

                let! typeNode =
                    variableDeclaration.``type``
                    |> Result.requireSome (
                        Report.readerError ("type node (TypeQuery)", "Missing type", typeQueryNode)
                    )

                match typeNode.kind with
                | Ts.SyntaxKind.TypeOperator ->
                    let typeOperatorNode = typeNode :?> Ts.TypeOperatorNode
                    return reader.ReadTypeOperatorNode typeOperatorNode

                | Ts.SyntaxKind.TupleType -> return reader.ReadTypeNode typeNode

                | unsupported ->
                    return!
                        Report.readerError (
                            "type node (TypeQuery)",
                            $"Unsupported declaration kind {unsupported.Name}",
                            typeQueryNode
                        )
                        |> Error

            }
            |> function
                | Ok glueType -> glueType
                | Error warning ->
                    reader.Warnings.Add warning
                    GlueType.Discard

        | None, _ ->
            let warning =
                Report.readerError (
                    "type node (TypeQuery)",
                    "Expected an Identifier",
                    typeQueryNode
                )

            reader.Warnings.Add warning
            GlueType.Primitive GluePrimitive.Any

        | Some symbol, _ ->
            // `typeof ns.X` resolves to the export alias of `X`, not to its declaration
            let symbol = resolveAlias checker symbol |> Option.defaultValue symbol

            // Try to find the declaration of the type, to get more information about it
            match symbol.declarations with
            | Some declarations when declarations.Count > 0 ->
                let declaration = declarations.[0]

                // Only a module holding values has an `Exports` type generated for it
                let hasValueExport (isOwnDeclaration: string -> Ts.Declaration -> bool) =
                    checker.getExportsOfModule symbol
                    |> Seq.exists (fun export ->
                        // `export default x` and `export { x } from` are aliases of the value
                        let export = resolveAlias checker export |> Option.defaultValue export

                        match export.flags with
                        | HasSymbolFlags Ts.SymbolFlags.Value ->
                            match export.declarations with
                            | Some declarations when declarations.Count > 0 ->
                                isOwnDeclaration export.name declarations.[0]
                            | _ -> false
                        | _ -> false
                    )

                match declaration.kind with
                | Ts.SyntaxKind.ClassDeclaration ->
                    let reference: GlueTypeReference =
                        {
                            Name = declaredName symbol |> Option.defaultValue symbol.name
                            FullName = checker.getFullyQualifiedName symbol
                            ModulePath =
                                modulePathForSymbol
                                    checker
                                    reader.PackageContext
                                    false
                                    (Some symbol)
                            TypeArguments = []
                            IsStandardLibrary = false
                            IsExternalInterface = false
                        }

                    // `Request extends typeof IncomingMessage` is read back through `InstanceType<Request>`
                    match typeQueryNode.parent.kind with
                    | _ when isExternalToPackages checker reader.PackageContext (Some symbol) ->
                        GlueType.TypeReference reference
                    | Ts.SyntaxKind.TypeParameter
                    | Ts.SyntaxKind.TypeReference
                    | Ts.SyntaxKind.ExpressionWithTypeArguments ->
                        let typeArguments =
                            match (declaration :?> Ts.ClassDeclaration).typeParameters with
                            | Some typeParameters ->
                                typeParameters
                                |> Seq.toList
                                |> List.map (fun _ -> GlueType.Primitive GluePrimitive.Any)
                            | None -> []

                        GlueType.TypeReference
                            { reference with
                                TypeArguments = typeArguments
                            }
                    | _ ->
                        // The transform of the class declares `Constructor` when the memory has the reference
                        reader.TypeMemory.Add(GlueType.ClassConstructor reference)
                        GlueType.ClassConstructor reference

                // `typeof DomEvent` of a namespace is the `Exports` of its F# module
                | Ts.SyntaxKind.ModuleDeclaration ->
                    if not (hasValueExport (fun _ _ -> true)) then
                        GlueType.Primitive GluePrimitive.Any
                    else
                        let moduleDeclaration = declaration :?> Ts.ModuleDeclaration

                        let rawName =
                            (unbox<Ts.Node> moduleDeclaration.name).getText()
                            |> Naming.removeSurroundingQuotes

                        // The suffix is part of the name to escape, as in `namespaceChain`
                        let moduleName =
                            if isTopLevelModuleDeclaration reader.PackageContext declaration then
                                Naming.sanitizeTypeName (rawName + "_")
                            else
                                Naming.sanitizeTypeName rawName

                        ({
                            Name = "Exports"
                            FullName = checker.getFullyQualifiedName symbol
                            ModulePath =
                                modulePathForSymbol
                                    checker
                                    reader.PackageContext
                                    false
                                    (Some symbol)
                                @ [ moduleName ]
                            TypeArguments = []
                            IsStandardLibrary = false
                            IsExternalInterface = false
                        }
                        : GlueTypeReference)
                        |> GlueType.TypeReference

                // `import * as foo from "./file"` used as `typeof foo` is the file module
                | Ts.SyntaxKind.SourceFile ->
                    let sourceFile = declaration :?> Ts.SourceFile

                    // A file re-exporting everything holds no value of its own
                    let isDeclaredHere (declaration: Ts.Declaration) =
                        String.normalizePath (declaration.getSourceFile().fileName) =
                            String.normalizePath sourceFile.fileName

                    // A value the `exports` map hides is not generated, a re-exported one is in the root `Exports`
                    let isGenerated (packageContext: PackageContext) name declaration =
                        isDeclaredHere declaration
                        && packageContext.IsImportable(sourceFile.fileName, name)
                        && (
                            match packageContext.TryFindPackage sourceFile.fileName with
                            | Some package ->
                                not (packageContext.IsHoisted(package, sourceFile.fileName, name))
                            | None -> true
                        )

                    match reader.PackageContext with
                    | Some packageContext when hasValueExport (isGenerated packageContext) ->
                        ({
                            Name = "Exports"
                            FullName = checker.getFullyQualifiedName symbol
                            ModulePath = packageContext.ModulePath sourceFile.fileName
                            TypeArguments = []
                            IsStandardLibrary = false
                            IsExternalInterface = false
                        }
                        : GlueTypeReference)
                        |> GlueType.TypeReference
                    | _ -> GlueType.Primitive GluePrimitive.Any

                // `typeof fn` is the function type, a generic one has no F# delegate at the use site
                | Ts.SyntaxKind.FunctionDeclaration ->
                    match reader.ReadNode declaration with
                    | GlueType.FunctionDeclaration info when not info.TypeParameters.IsEmpty ->
                        GlueType.Primitive GluePrimitive.Any
                    | GlueType.FunctionDeclaration info ->
                        ({
                            Documentation = info.Documentation
                            Type = info.Type
                            TypeParameters = info.TypeParameters
                            OwnTypeParameterNames = []
                            Parameters = info.Parameters
                        }
                        : GlueFunctionType)
                        |> GlueType.FunctionType
                    | glueType -> glueType
                | Ts.SyntaxKind.MethodDeclaration
                | Ts.SyntaxKind.MethodSignature ->
                    // `typeof YAMLMap.prototype.add` leaves the type parameters of `YAMLMap<K, V>` free
                    let inScope =
                        let rec collect (node: Ts.Node) (acc: string list) =
                            if isNull node then
                                acc
                            else
                                let typeParameters: Ts.NodeArray<Ts.TypeParameterDeclaration> option =
                                    node?typeParameters

                                let names =
                                    typeParameters
                                    |> Option.map (
                                        Seq.toList
                                        >> List.map (fun typeParameter ->
                                            identifierText typeParameter.name
                                        )
                                    )
                                    |> Option.defaultValue []

                                collect node.parent (acc @ names)

                        collect (typeQueryNode :> Ts.Node) [] |> set

                    let toFunctionDeclaration
                        (name: string)
                        (documentation: GlueComment list)
                        (parameters: GlueParameter list)
                        (returnType: GlueType)
                        =
                        let free =
                            [
                                yield! GlueSubstitution.mentionedTypeParameters returnType
                                for parameter in parameters do
                                    yield! GlueSubstitution.mentionedTypeParameters parameter.Type
                            ]
                            |> List.filter (fun name -> not (inScope.Contains name))
                            |> List.map (fun name -> name, GlueType.Primitive GluePrimitive.Any)
                            |> Map.ofList

                        ({
                            Documentation = documentation
                            IsDeclared = true
                            Name = name
                            Type = GlueSubstitution.substitute free returnType
                            Parameters =
                                parameters |> List.map (GlueSubstitution.substituteParameter free)
                            TypeParameters = []
                        }
                        : GlueFunctionDeclaration)
                        |> GlueType.FunctionDeclaration

                    match reader.ReadDeclaration declaration with
                    | GlueMember.Method info ->
                        toFunctionDeclaration info.Name info.Documentation info.Parameters info.Type
                    | GlueMember.MethodSignature info ->
                        toFunctionDeclaration info.Name info.Documentation info.Parameters info.Type
                    | _ -> GlueType.Primitive GluePrimitive.Any
                // `typeof Promise` is the `PromiseConstructor` interface of the library, it has no binding
                | _ when isFromEs5Lib (Some symbol) || isFromEsLib (Some symbol) ->
                    GlueType.Primitive GluePrimitive.Any
                // `typeof fn` where `const fn: (x: number) => void`: the symbol is the anonymous type
                | Ts.SyntaxKind.FunctionType
                | Ts.SyntaxKind.ConstructorType
                | Ts.SyntaxKind.TypeLiteral
                | Ts.SyntaxKind.MappedType ->
                    if reader.InProgress.TypeQueryDeclarations.Contains declaration then
                        GlueType.Primitive GluePrimitive.Any
                    else
                        withInProgress
                            reader.InProgress.TypeQueryDeclarations
                            declaration
                            (fun () -> reader.ReadTypeNode(declaration :?> Ts.TypeNode))
                | _ ->
                    if reader.InProgress.TypeQueryDeclarations.Contains declaration then
                        GlueType.Primitive GluePrimitive.Any
                    else
                        withInProgress
                            reader.InProgress.TypeQueryDeclarations
                            declaration
                            (fun () -> reader.ReadNode declaration)

            | _ -> GlueType.Primitive GluePrimitive.Any

    | HasTypeFlags Ts.TypeFlags.StringLiteral
    | HasTypeFlags Ts.TypeFlags.NumberLiteral ->
        match typ with
        | Type.StringLiteral.String value -> GlueType.Literal(GlueLiteral.String value)
        | Type.NumberLiteral.Int value -> GlueType.Literal(GlueLiteral.Int value)
        | Type.NumberLiteral.Float value -> GlueType.Literal(GlueLiteral.Float value)
        | _ -> primitiveOfFlags typ

    | _ -> primitiveOfFlags typ
