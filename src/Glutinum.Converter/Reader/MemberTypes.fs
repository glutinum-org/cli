module Glutinum.Converter.Reader.MemberTypes

open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types
open TypeScript
open Fable.Core.JsInterop
open Glutinum.Converter.Reader.Utils

// Properties created by a mapped type (e.g. `{ [K in Keys]: string }`) have no declaration
type IntersectionTypePropertyResult =
    | Single of Ts.Symbol * Ts.Declaration
    | WithoutDeclaration of Ts.Symbol
    | ForceAny

let readPropertyWithoutDeclaration
    (reader: ITypeScriptReader)
    (contextNode: Ts.Node)
    (property: Ts.Symbol)
    : GlueMember option
    =
    let typ = reader.checker.getTypeOfSymbol property

    match tryReadSynthesizedType reader None contextNode typ with
    | Some propertyType ->
        ({
            Name = property.name
            Documentation = []
            Type = propertyType
            IsOptional =
                match property.flags with
                | HasSymbolFlags Ts.SymbolFlags.Optional -> true
                | _ -> false
            IsStatic = false
            Accessor = GlueAccessor.ReadWrite
            IsPrivate = false
        }
        : GlueProperty)
        |> GlueMember.Property
        |> Some
    | None ->
        Report.readerError (
            "type node",
            $"Could not resolve the type of the property '%s{property.name}'",
            contextNode
        )
        |> reader.Warnings.Add

        None

// The declaration of a member of an instantiated generic type (e.g. `Foo<string>`)
// only refers to the type parameters, the checker knows the instantiated type
let readInstantiatedMember
    (reader: ITypeScriptReader)
    (contextNode: Ts.Node)
    (property: Ts.Symbol)
    (declaration: Ts.Declaration)
    : GlueMember list
    =
    let checker = reader.checker
    let instantiatedType = checker.getTypeOfSymbol property

    let isInstantiated =
        not (isNull declaration?symbol)
        && not (obj.ReferenceEquals(instantiatedType, checker.getTypeOfSymbol declaration?symbol))

    if not isInstantiated then
        reader.ReadMember declaration
    else
        let declaredMember = reader.ReadDeclaration declaration

        let instantiatedMember =
            tryReadSynthesizedType
                reader
                (enclosingDeclarationOf contextNode)
                contextNode
                instantiatedType

        match declaredMember, instantiatedMember with
        | GlueMember.Property info, Some typ -> [ GlueMember.Property { info with Type = typ } ]
        | GlueMember.MethodSignature info, Some(GlueType.FunctionType functionType) ->
            [
                GlueMember.MethodSignature
                    { info with
                        Parameters = functionType.Parameters
                        Type = functionType.Type
                    }
            ]
        | GlueMember.Method info, Some(GlueType.FunctionType functionType) ->
            [
                GlueMember.Method
                    { info with
                        Parameters = functionType.Parameters
                        Type = functionType.Type
                    }
            ]
        | declaredMember, _ -> [ declaredMember ]

let private readSynthesizedDeclaration
    (reader: ITypeScriptReader)
    (parent: Ts.Node)
    (synthesized: Ts.Node option)
    : GlueMember option
    =
    synthesized
    |> Option.map (fun declaration ->
        // The type parameters of the signature enclose the callbacks of its
        // parameters, the parent encloses the signature
        declaration?parent <- parent

        withSyntheticContext
            reader
            declaration
            (fun () -> reader.ReadDeclaration(declaration :?> Ts.Declaration))
    )

// The signature of `IRouterHandler<this>` is the declared one with `T` substituted
let readSynthesizedCallSignature
    (reader: ITypeScriptReader)
    (enclosingDeclaration: Ts.Node option)
    (parent: Ts.Node)
    (signature: Ts.Signature)
    : GlueMember option
    =
    reader.checker?signatureToSignatureDeclaration (
        signature,
        Ts.SyntaxKind.CallSignature,
        enclosingDeclaration,
        typeNodeBuilderFlags
    )
    |> readSynthesizedDeclaration reader parent

let readSynthesizedIndexSignature
    (reader: ITypeScriptReader)
    (enclosingDeclaration: Ts.Node option)
    (parent: Ts.Node)
    (indexInfo: Ts.IndexInfo)
    : GlueMember option
    =
    reader.checker.indexInfoToIndexSignatureDeclaration (
        indexInfo,
        enclosingDeclaration,
        Some typeNodeBuilderFlags
    )
    |> Option.map (fun declaration -> declaration :> Ts.Node)
    |> readSynthesizedDeclaration reader parent
