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

let private isOptionalSymbol (property: Ts.Symbol) =
    match property.flags with
    | HasSymbolFlags Ts.SymbolFlags.Optional -> true
    | _ -> false

// 262144 is `CheckFlags.Mapped` and 8 is `CheckFlags.Readonly`, internal to TypeScript
let private mappedAccessor (property: Ts.Symbol) : GlueAccessor option =
    let checkFlags: int = ts?getCheckFlags (property)

    if checkFlags &&& 262144 = 0 then
        None
    elif checkFlags &&& 8 <> 0 then
        Some GlueAccessor.ReadOnly
    else
        Some GlueAccessor.ReadWrite

let private withSymbolModifiers
    (property: Ts.Symbol)
    (declaration: Ts.Declaration)
    (glueMember: GlueMember)
    =
    let isOptional = isOptionalSymbol property

    // `typeof ns`: the variable an export specifier names is not a read-only property for TypeScript
    let accessor =
        match declaration.kind with
        | Ts.SyntaxKind.PropertySignature
        | Ts.SyntaxKind.PropertyDeclaration
        | Ts.SyntaxKind.MethodSignature -> mappedAccessor property
        | _ -> None

    match glueMember with
    | GlueMember.Property info ->
        GlueMember.Property
            { info with
                IsOptional = isOptional
                Accessor = accessor |> Option.defaultValue info.Accessor
            }
    | GlueMember.MethodSignature info ->
        match accessor with
        | Some GlueAccessor.ReadOnly when isOptional ->
            ({
                Name = info.Name
                Documentation = info.Documentation
                Type =
                    GlueType.FunctionType
                        {
                            Documentation = info.Documentation
                            Type = info.Type
                            TypeParameters = info.TypeParameters
                            OwnTypeParameterNames = info.TypeParameters |> List.map _.Name
                            Parameters = info.Parameters
                        }
                IsOptional = true
                IsStatic = false
                Accessor = GlueAccessor.ReadOnly
                IsPrivate = false
            }
            : GlueProperty)
            |> GlueMember.Property
        | _ -> GlueMember.MethodSignature { info with IsOptional = isOptional }
    | GlueMember.Method info -> GlueMember.Method { info with IsOptional = isOptional }
    | glueMember -> glueMember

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
            IsOptional = isOptionalSymbol property
            IsStatic = false
            Accessor = mappedAccessor property |> Option.defaultValue GlueAccessor.ReadWrite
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
    let symbolType = checker.getTypeOfSymbol property

    // The type of an optional member includes `undefined`
    let instantiatedType =
        match declaration.kind with
        | Ts.SyntaxKind.MethodSignature
        | Ts.SyntaxKind.MethodDeclaration when isOptionalSymbol property ->
            checker.getNonNullableType symbolType
        | _ -> symbolType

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
    |> List.map (withSymbolModifiers property declaration)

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
