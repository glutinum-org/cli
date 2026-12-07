module Glutinum.Converter.Reader.InterfaceDeclaration

open TypeScript
open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types

let readInterfaceDeclaration
    (reader: ITypeScriptReader)
    (declaration: Ts.InterfaceDeclaration)
    : GlueInterface
    =

    let symbolOpt = reader.checker.getSymbolAtLocation declaration.name

    // `interface NodeList` of `iterable.d.ts` completes the one of `index.d.ts`
    let otherDeclarations =
        match symbolOpt with
        | Some symbol ->
            match Utils.mainDeclaration reader.PackageContext symbol with
            | Some main when obj.ReferenceEquals(main, declaration) ->
                Utils.otherFileInterfaceDeclarations reader.PackageContext symbol declaration
            | _ -> []
        | None -> []

    let members =
        declaration :: otherDeclarations
        |> List.collect (fun declaration ->
            Utils.readModuleHeritageMembers reader declaration.heritageClauses
            @ (declaration.members |> Seq.toList |> List.map unbox |> reader.ReadMembers)
        )

    let typeParameters =
        let own = reader.ReadTypeParameters declaration.typeParameters

        let declarations =
            reader.checker.getSymbolAtLocation declaration.name
            |> Option.bind (fun symbol -> symbol.declarations)
            |> Option.map Seq.toList
            |> Option.defaultValue []

        let others () =
            declarations
            |> List.filter (fun other ->
                other.kind = Ts.SyntaxKind.InterfaceDeclaration
                && not (obj.ReferenceEquals(other, declaration))
            )
            |> List.map (fun other ->
                reader.ReadTypeParameters (other :?> Ts.InterfaceDeclaration).typeParameters
            )

        let mergesWithClass =
            declarations
            |> List.exists (fun other -> other.kind = Ts.SyntaxKind.ClassDeclaration)

        // `interface Container {}` merged with `interface Container<C>` in another file
        if own.IsEmpty && not mergesWithClass then
            others ()
            |> List.fold
                (fun longest other ->
                    if List.length other > List.length longest then
                        other
                    else
                        longest
                )
                []
        // `interface AsyncIterator<T, TReturn, TNext>` merged with
        // `interface AsyncIterator<T, TReturn = any, TNext = any>` in another file
        elif own |> List.forall (fun typeParameter -> typeParameter.Default.IsSome) then
            own
        else
            let othersDefaults = others ()

            own
            |> List.mapi (fun index typeParameter ->
                if typeParameter.Default.IsSome then
                    typeParameter
                else
                    { typeParameter with
                        Default =
                            othersDefaults
                            |> List.tryPick (fun others ->
                                others |> List.tryItem index |> Option.bind _.Default
                            )
                    }
            )

    {
        Documentation = reader.ReadDocumentationFromNode declaration
        FullName = Utils.getFullNameOrEmpty reader.checker declaration
        Name = declaration.name.getText ()
        Members = members
        TypeParameters = typeParameters
        HeritageClauses =
            declaration :: otherDeclarations
            |> List.collect (fun declaration ->
                Utils.readHeritageClauses reader declaration.heritageClauses
            )
            |> List.distinct
    }

/// <summary>
/// <c>interface Blob extends _Blob {}</c> of <c>@types/node</c> redeclares a type of the DOM lib,
/// with no member of its own: the declaration of the external binding is the one carrying the API
/// </summary>
let tryReadExternalRedeclaration
    (reader: ITypeScriptReader)
    (declaration: Ts.InterfaceDeclaration)
    (glueInterface: GlueInterface)
    : GlueType option
    =
    if not glueInterface.Members.IsEmpty then
        None
    else
        match reader.PackageContext, reader.checker.getSymbolAtLocation declaration.name with
        | Some packageContext, Some symbol ->
            symbol.declarations
            |> Option.map Seq.toList
            |> Option.defaultValue []
            |> List.tryPick (fun other ->
                packageContext.TryFindExternalModulePath(
                    (unbox<Ts.Node> other).getSourceFile().fileName
                )
            )
            |> Option.map (fun modulePath ->
                ({
                    Name = glueInterface.Name
                    Declaration = GlueType.Interface glueInterface
                    ModulePath = modulePath
                }
                : GlueReExport)
                |> GlueType.ReExport
            )
        | _ -> None
