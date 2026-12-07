module Glutinum.Converter.Reader.ClassDeclaration

open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types
open Glutinum.Converter.Reader.Utils
open TypeScript
open Fable.Core.JsInterop

let readClassDeclaration
    (reader: ITypeScriptReader)
    (classDeclaration: Ts.ClassDeclaration)
    : GlueType
    =

    let name = unbox<Ts.Identifier> classDeclaration.name

    let members = classDeclaration.members |> Seq.toList

    let constructors, members =
        members
        |> List.partition (fun m ->
            match m.kind with
            | Ts.SyntaxKind.Constructor -> true
            | _ -> false
        )

    let constructors =
        constructors
        |> List.choose (fun m ->
            match m.kind with
            | Ts.SyntaxKind.Constructor ->
                let constructor = m :?> Ts.ConstructorDeclaration

                ({
                    Documentation = reader.ReadDocumentationFromSignature constructor
                    Parameters = reader.ReadParameters constructor.parameters
                }
                : GlueConstructor)
                |> Some

            | _ -> None
        )

    // A caller has no access to a protected member
    let members =
        members
        |> List.filter (fun classElement ->
            not (
                ModifierUtil.HasModifier(
                    unbox<Ts.NodeArray<Ts.ModifierLike> option> classElement?modifiers,
                    Ts.SyntaxKind.ProtectedKeyword
                )
            )
        )
        |> List.collect reader.ReadMember

    let members =
        let declaredNames =
            classDeclaration.members
            |> Seq.choose (fun element ->
                if isNull element?name then
                    None
                else
                    Some(identifierText element?name)
            )
            |> Set.ofSeq

        let thisType =
            {
                Name = name.getText ()
                TypeParameters = reader.ReadTypeParameters classDeclaration.typeParameters
            }
            |> GlueType.ThisType

        members
        @ (readInheritedNestedThisMethods reader classDeclaration.heritageClauses declaredNames
           |> List.map (GlueSubstitution.substituteMember (Map.ofList [ "this", thisType ])))

    let isDefaultExport =
        ModifierUtil.HasModifier(classDeclaration.modifiers, Ts.SyntaxKind.DefaultKeyword)
        || Utils.isDefaultInExportList classDeclaration (name.getText ())

    let exportedName =
        if isDefaultExport then
            name.getText ()
        else
            Utils.exportedDeclarationName classDeclaration (name.getText ())

    let classDeclaration =
        {
            Documentation = reader.ReadDocumentationFromNode classDeclaration
            FullName = Utils.getFullNameOrEmpty reader.checker classDeclaration
            Name = exportedName
            Constructors = constructors
            Members = members
            TypeParameters = reader.ReadTypeParameters classDeclaration.typeParameters
            HeritageClauses = readHeritageClauses reader classDeclaration.heritageClauses
            IsExported =
                isDefaultExport
                || Utils.isExportedDeclaration classDeclaration (Set.singleton (name.getText ()))
                || Utils.isExportAssignmentTarget classDeclaration (Set.singleton (name.getText ()))
        }
        |> GlueType.ClassDeclaration

    if isDefaultExport then
        classDeclaration |> GlueType.ExportDefault
    else
        classDeclaration
