/// <summary>
/// Glue AST aims to reflect the TypeScript AST as closely as possible
/// while being easy to manipulate for converting to F# AST and "optimising"
/// portion of the code.
///
/// Optimising in this context means for example converting a method taking
/// literal union into F# overloaded methods. This makes the F# API feels more
/// native and easier to use.
///
/// Sementics in the Glue AST follows the TypeScript sementics.
/// </summary>
module rec Glutinum.Converter.GlueAST

type GlueCommentParam =
    { Name: string; Content: string option }

type GlueCommentTypeParam =
    {
        TypeName: string
        Content: string option
    }

[<RequireQualifiedAccess>]
type GlueComment =
    | Summary of string list
    | Returns of string
    | Param of GlueCommentParam
    | Deprecated of string option
    | Remarks of string
    | DefaultValue of string
    | Example of string
    | TypeParam of GlueCommentTypeParam
    | Throws of string

type GlueParameter =
    {
        Name: string
        IsOptional: bool
        IsSpread: bool
        Type: GlueType
    }

type GlueTypeParameter =
    {
        Name: string
        Constraint: GlueType option
        Default: GlueType option
    }

type GlueMethod =
    {
        Name: string
        Documentation: GlueComment list
        TypeParameters: GlueTypeParameter list
        Parameters: GlueParameter list
        Type: GlueType
        IsOptional: bool
        IsStatic: bool
    }

type GlueCallSignature =
    {
        TypeParameters: GlueTypeParameter list
        Parameters: GlueParameter list
        Type: GlueType
    }

[<RequireQualifiedAccess>]
type GlueAccessor =
    | ReadOnly
    | WriteOnly
    | ReadWrite

type GlueProperty =
    {
        Name: string
        Documentation: GlueComment list
        Type: GlueType
        IsStatic: bool
        IsOptional: bool
        Accessor: GlueAccessor
        IsPrivate: bool
    }

type GlueSetAccessor =
    {
        Name: string
        Documentation: GlueComment list
        ArgumentType: GlueType
        IsStatic: bool
        IsPrivate: bool
    }

type GlueGetAccessor =
    {
        Name: string
        Documentation: GlueComment list
        Type: GlueType
        IsStatic: bool
        IsPrivate: bool
    }

type GlueIndexSignature =
    {
        Parameters: GlueParameter list
        Type: GlueType
        IsReadOnly: bool
    }

type GlueMethodSignature =
    {
        Name: string
        Documentation: GlueComment list
        TypeParameters: GlueTypeParameter list
        Parameters: GlueParameter list
        Type: GlueType
        IsOptional: bool
    }

type GlueConstructSignature =
    {
        Parameters: GlueParameter list
        Type: GlueType
    }

[<RequireQualifiedAccess>]
type GlueMember =
    | Method of GlueMethod
    | Property of GlueProperty
    | GetAccessor of GlueGetAccessor
    | SetAccessor of GlueSetAccessor
    | CallSignature of GlueCallSignature
    | IndexSignature of GlueIndexSignature
    | MethodSignature of GlueMethodSignature
    | ConstructSignature of GlueConstructSignature

    member this.TryGetAccessor() =
        match this with
        | Property p -> Some p.Accessor
        | GetAccessor _ -> Some GlueAccessor.ReadOnly
        | SetAccessor _ -> Some GlueAccessor.WriteOnly
        | Method _
        | CallSignature _
        | IndexSignature _
        | MethodSignature _
        | ConstructSignature _ -> None

    member this.Documentation =
        match this with
        | Method info -> info.Documentation
        | Property info -> info.Documentation
        | GetAccessor info -> info.Documentation
        | SetAccessor info -> info.Documentation
        | MethodSignature info -> info.Documentation
        | CallSignature _
        | IndexSignature _
        | ConstructSignature _ -> []

    member this.TypeParameters =
        match this with
        | Method methodInfo -> methodInfo.Type.TypeParameters
        | Property propertyInfo -> propertyInfo.Type.TypeParameters
        | GetAccessor _ -> []
        | SetAccessor _ -> []
        | CallSignature callSignatureInfo -> callSignatureInfo.Type.TypeParameters
        | IndexSignature indexSignatureInfo -> indexSignatureInfo.Type.TypeParameters
        | MethodSignature methodSignatureInfo -> methodSignatureInfo.Type.TypeParameters
        | ConstructSignature constructSignatureInfo -> constructSignatureInfo.Type.TypeParameters

type GlueInterface =
    {
        Documentation: GlueComment list
        FullName: string
        Name: string
        Members: GlueMember list
        TypeParameters: GlueTypeParameter list
        HeritageClauses: GlueType list
    }

type GlueTypeLiteral =
    {
        Members: GlueMember list
        /// The node declaring the anonymous type, two references to it are the same type
        Id: string option
    }

type GlueVariable =
    {
        Documentation: GlueComment list
        Name: string
        Type: GlueType
    }

[<RequireQualifiedAccess>]
type GluePrimitive =
    | String
    | Int
    | Float
    | Bool
    | Unit
    | Number
    | Any
    | Null
    | Undefined
    | Object
    | Symbol
    | Never
    | BigInt

[<RequireQualifiedAccess>]
type GlueLiteral =
    | String of string
    | Int of int
    | Float of float
    | Bool of bool
    | Null

    member this.ToText() =
        match this with
        | String value -> value
        | Int value -> string value
        | Float value -> string value
        | Bool value -> string value
        | Null -> "null"

type GlueEnumMember = { Name: string; Value: GlueLiteral }

type GlueEnum =
    {
        Name: string
        Members: GlueEnumMember list
    }

type GlueTypeAliasDeclaration =
    {
        Documentation: GlueComment list
        FullName: string
        Name: string
        Type: GlueType
        TypeParameters: GlueTypeParameter list
    }

type GlueFunctionDeclaration =
    {
        Documentation: GlueComment list
        IsDeclared: bool
        Name: string
        Type: GlueType
        Parameters: GlueParameter list
        TypeParameters: GlueTypeParameter list
    }

type GlueModuleDeclaration =
    {
        Documentation: GlueComment list
        Name: string
        IsTopLevel: bool
        IsNamespace: bool
        /// `global { }`: the declarations are globals of the package
        IsGlobal: bool
        /// `declare namespace x_exports { export { a } }` of a bundled file is reached through `typeof` only
        IsExported: bool
        IsRecursive: bool
        Types: GlueType list
    }

type GlueConstructor =
    {
        Documentation: GlueComment list
        Parameters: GlueParameter list
    }

type GlueClassDeclaration =
    {
        Documentation: GlueComment list
        FullName: string
        Name: string
        Constructors: GlueConstructor list
        Members: GlueMember list
        TypeParameters: GlueTypeParameter list
        HeritageClauses: GlueType list
        /// `declare class X` without `export` in a module file is a type only
        IsExported: bool
    }

type GlueTypeReference =
    {
        Name: string
        FullName: string
        /// F# modules qualifying the reference in package mode, empty otherwise
        ModulePath: string list
        TypeArguments: GlueType list
        // Should we replace that with a real computation of the FullName
        // and use it to determine if it's from standard library?
        // I think right now, we don't have a correct FullName because I didn't know how to get it
        // but a few days ago, I found a way to access the source file information
        // this is how the isStandardLibrary is determined
        // so we can perhaps revisit the FullName reader logic with this new knowledge
        IsStandardLibrary: bool
        IsExternalInterface: bool
    }

type GlueTypeUnion = GlueTypeUnion of GlueType list

type GlueFunctionType =
    {
        Documentation: GlueComment list
        Type: GlueType
        // When generating F# delegates, we need to have access to the TypeParameters or the parent type
        // To avoid passing it TypeParameters around in Transform, for now we add it here
        // even if it doesn't make sense for TypeScript
        TypeParameters: GlueTypeParameter list
        /// The type parameters declared by the function itself, `<T>(x: T) => T`
        OwnTypeParameterNames: string list
        Parameters: GlueParameter list
    }

type NamedTupleType = { Name: string; Type: GlueType }

type GlueRecord =
    {
        KeyType: GlueType
        ValueType: GlueType
    }

[<RequireQualifiedAccess>]
type GlueReadonly =
    | Members of GlueMember list
    | Union of GlueInterface list

[<RequireQualifiedAccess>]
type GlueUtilityType =
    | Partial of GlueInterface
    | Record of GlueRecord
    | ReturnType of GlueType
    | ThisParameterType of GlueType
    | Omit of GlueMember list
    | Pick of GlueMember list
    | Readonly of GlueReadonly

    member this.TypeParameters =
        match this with
        | Partial info -> info.TypeParameters
        | Record _ -> []
        | ReturnType returnType -> returnType.TypeParameters
        | ThisParameterType thisType -> thisType.TypeParameters
        | Omit members
        | Pick members -> members |> List.collect (fun memberInfo -> memberInfo.TypeParameters)
        | Readonly(GlueReadonly.Members members) ->
            members |> List.collect (fun memberInfo -> memberInfo.TypeParameters)
        | Readonly(GlueReadonly.Union interfaces) ->
            interfaces |> List.collect (fun interfaceInfo -> interfaceInfo.TypeParameters)

type GlueMappedType =
    {
        TypeParameter: GlueTypeParameter
        Type: GlueType option
    }

type GlueIndexedAccessType =
    {
        IndexType: GlueType
        ObjectType: GlueType
    }

/// `Id` is set for one instantiation of a generic type the checker resolved, a
/// `SpecializationReference` inside its members refers back to it through `Id`
type GlueIntersectionOfReferences =
    {
        Id: string option
        Name: string option
        /// The module beside the type alias the type is an instantiation of, the type is
        /// declared there instead of in the scope reaching it
        Module: string option
        References: GlueType list
        Members: GlueMember list
    }

type GlueThisType =
    {
        Name: string
        TypeParameters: GlueTypeParameter list
    }

[<RequireQualifiedAccess>]
type GlueType =
    | Discard
    | Interface of GlueInterface
    | Variable of GlueVariable
    | Primitive of GluePrimitive
    | Enum of GlueEnum
    | TypeAliasDeclaration of GlueTypeAliasDeclaration
    | FunctionDeclaration of GlueFunctionDeclaration
    | Union of GlueTypeUnion
    | Literal of GlueLiteral
    | KeyOf of GlueType
    | IndexedAccessType of GlueIndexedAccessType
    | ModuleDeclaration of GlueModuleDeclaration
    | ClassDeclaration of GlueClassDeclaration
    | TypeReference of GlueTypeReference
    | Array of GlueType
    | FunctionType of GlueFunctionType
    | TypeParameter of string
    | ThisType of GlueThisType
    | TupleType of GlueType list
    | NamedTupleType of NamedTupleType
    | IntersectionType of GlueMember list
    /// An intersection F# can only express by inheriting each of its constituents
    | IntersectionOfReferences of GlueIntersectionOfReferences
    | SpecializationReference of id: string
    | TypeLiteral of GlueTypeLiteral
    | OptionalType of GlueType
    | Unknown
    | ExportDefault of GlueType
    | TemplateLiteral
    | UtilityType of GlueUtilityType
    | MappedType of GlueMappedType
    | ConstructorType of GlueConstructSignature
    /// `typeof SomeClass`, the class itself with its constructors and static members
    | ClassConstructor of GlueTypeReference
    | ReadOnly of GlueType
    /// A `.d.ts` file (or a whole package) generated as an F# module in package mode
    | FileModule of GlueFileModule
    /// A declaration re-exported from another file (`export { X } from "./x"`)
    | ReExport of GlueReExport
    /// `T extends U ? A : B` the checker can't resolve without the type arguments
    | ConditionalType of GlueConditionalType

    member this.Name =
        match this with
        | Interface info -> info.Name
        | Variable info -> info.Name
        | Primitive info ->
            match info with
            | GluePrimitive.String -> "string"
            | GluePrimitive.Int -> "int"
            | GluePrimitive.Float -> "float"
            | GluePrimitive.Bool -> "bool"
            | GluePrimitive.Unit -> "unit"
            | GluePrimitive.Number -> "float"
            | GluePrimitive.Any -> "obj"
            | GluePrimitive.Null -> "obj option"
            | GluePrimitive.Undefined -> "obj"
            | GluePrimitive.Object -> "obj"
            | GluePrimitive.Symbol -> "obj"
            | GluePrimitive.BigInt -> "bigint"
            | GluePrimitive.Never -> "obj"
        | TemplateLiteral -> "string"
        | Enum info -> info.Name
        | TypeAliasDeclaration info -> info.Name
        | TypeParameter name -> name
        | Literal info -> info.ToText()
        | KeyOf _ -> "string"
        | FunctionDeclaration info -> info.Name
        | ModuleDeclaration info -> info.Name
        | ClassDeclaration info -> info.Name
        | TypeReference info -> info.Name
        | Array info -> $"ResizeArray<{info.Name}>"
        | ReadOnly info ->
            match info with
            | Array arrayInfo -> $"ReadonlyArray<{arrayInfo.Name}>"
            | _ -> info.Name
        | ThisType thisTypeInfo -> thisTypeInfo.Name
        | Union(GlueTypeUnion cases) -> cases |> List.map (fun x -> x.Name) |> String.concat (" | ")
        | NamedTupleType _
        | TypeLiteral _
        | IntersectionType _
        | IntersectionOfReferences _
        | SpecializationReference _
        | IndexedAccessType _
        | FunctionType _
        | TupleType _
        | OptionalType _ // TODO: Should we take the name of the underlying type and add option to it?
        | Discard
        | ExportDefault _
        | ConstructorType _
        | FileModule _
        | ConditionalType _
        | Unknown -> "obj"
        | ReExport info -> info.Name
        | ClassConstructor info -> info.Name
        | UtilityType utilityType ->
            match utilityType with
            | GlueUtilityType.Partial _
            | GlueUtilityType.Omit _
            | GlueUtilityType.Pick _
            | GlueUtilityType.Readonly _
            | GlueUtilityType.Record _ -> "obj"
            | GlueUtilityType.ReturnType returnType -> returnType.Name
            | GlueUtilityType.ThisParameterType thisType -> thisType.Name
        | MappedType _ -> "obj"

    member this.TypeParameters =
        match this with
        | Interface info -> info.TypeParameters
        | TypeAliasDeclaration info -> info.TypeParameters
        | ClassDeclaration info -> info.TypeParameters
        | TypeReference info ->
            info.TypeArguments
            |> List.map (fun t ->
                {
                    Name = t.Name
                    Constraint = None
                    Default = None
                }
            )
        | FunctionDeclaration info -> info.TypeParameters
        | Variable info -> info.Type.TypeParameters
        | Union(GlueTypeUnion cases) -> cases |> List.collect (fun t -> t.TypeParameters)
        | KeyOf info -> info.TypeParameters
        | Array info -> info.TypeParameters
        | FunctionType info -> info.TypeParameters
        | ThisType thisTypeInfo -> thisTypeInfo.TypeParameters
        | TupleType cases -> cases |> List.collect (fun t -> t.TypeParameters)
        | NamedTupleType info -> info.Type.TypeParameters
        | OptionalType info -> info.TypeParameters
        | MappedType info -> [ info.TypeParameter ]
        | ReadOnly info -> info.TypeParameters
        | IntersectionType members ->
            members |> List.collect (fun memberInfo -> memberInfo.TypeParameters)
        | IntersectionOfReferences { References = references } ->
            references |> List.collect (fun reference -> reference.TypeParameters)
        | UtilityType info -> info.TypeParameters
        | Unknown
        | ExportDefault _
        | TemplateLiteral
        | Discard
        | Primitive _
        | Enum _
        | Literal _
        | IndexedAccessType _
        | ModuleDeclaration _
        | TypeParameter _
        | TypeLiteral _
        | FileModule _
        | ReExport _
        | ConditionalType _
        | SpecializationReference _
        | ClassConstructor _
        | ConstructorType _ -> []

and GlueFileModule =
    {
        Name: string
        /// JavaScript module to import the file's exports from
        ImportSpecifier: string
        /// The declarations a public entry re-exports, with the specifier to import each from
        SymbolSpecifiers: Map<string, string>
        /// The file is a script: its declarations are globals instead of exports
        IsGlobal: bool
        /// The package the file belongs to ships JavaScript: its values can be imported
        HasRuntime: bool
        Types: GlueType list
    }

and GlueConditionalType =
    {
        CheckType: GlueType
        ExtendsType: GlueType
        TrueType: GlueType
        FalseType: GlueType
        /// `infer T` of the extends type, `ExtendsType` and `TrueType` name it as a type parameter
        Inferred: GlueTypeParameter list
    }

and GlueReExport =
    {
        /// Name under which the declaration is exported
        Name: string
        /// The declaration in its own file
        Declaration: GlueType
        /// F# modules qualifying the declaration, empty when it lives at the top level
        ModulePath: string list
    }

module GlueModifiers =

    let callableType (signatures: GlueCallSignature list) : GlueType =
        GlueType.TypeLiteral
            {
                Members = signatures |> List.map GlueMember.CallSignature
                Id = None
            }

    let private callSignatures (glueMember: GlueMember) : GlueCallSignature list option =
        match glueMember with
        | GlueMember.Property {
                                  IsOptional = true
                                  Accessor = GlueAccessor.ReadOnly
                                  Type = GlueType.FunctionType functionType
                              } ->
            Some
                [
                    {
                        TypeParameters =
                            functionType.TypeParameters
                            |> List.filter (fun typeParameter ->
                                List.contains typeParameter.Name functionType.OwnTypeParameterNames
                            )
                        Parameters = functionType.Parameters
                        Type = functionType.Type
                    }
                ]
        | GlueMember.Property {
                                  IsOptional = true
                                  Accessor = GlueAccessor.ReadOnly
                                  Type = GlueType.TypeLiteral { Members = members; Id = None }
                              } ->
            let signatures =
                members
                |> List.choose (
                    function
                    | GlueMember.CallSignature signature -> Some signature
                    | _ -> None
                )

            if signatures.Length = members.Length then
                Some signatures
            else
                None
        | _ -> None

    /// `members` are read from the method declarations of one property
    let mergeReadOnlyOverloads (members: GlueMember list) : GlueMember list =
        match members with
        | GlueMember.Property first :: _ :: _ ->
            let signatures = members |> List.map callSignatures

            if signatures |> List.forall Option.isSome then
                [
                    GlueMember.Property
                        { first with
                            Type =
                                signatures |> List.collect (Option.defaultValue []) |> callableType
                        }
                ]
            else
                members
        | _ -> members

    let apply
        (isOptional: bool)
        (accessor: GlueAccessor option)
        (glueMember: GlueMember)
        : GlueMember
        =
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
                        if info.TypeParameters.IsEmpty then
                            GlueType.FunctionType
                                {
                                    Documentation = info.Documentation
                                    Type = info.Type
                                    TypeParameters = []
                                    OwnTypeParameterNames = []
                                    Parameters = info.Parameters
                                }
                        else
                            callableType
                                [
                                    {
                                        TypeParameters = info.TypeParameters
                                        Parameters = info.Parameters
                                        Type = info.Type
                                    }
                                ]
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

/// Replace the type parameters of a declaration by type arguments
module GlueSubstitution =

    let rec mentionedTypeParameters (glueType: GlueType) : string list =
        match glueType with
        | GlueType.TypeParameter name -> [ name ]
        | GlueType.TypeReference typeReference ->
            typeReference.TypeArguments |> List.collect mentionedTypeParameters
        | GlueType.Array glueType
        | GlueType.ReadOnly glueType
        | GlueType.OptionalType glueType
        | GlueType.KeyOf glueType -> mentionedTypeParameters glueType
        | GlueType.Union(GlueTypeUnion cases) -> cases |> List.collect mentionedTypeParameters
        | GlueType.TupleType glueTypes -> glueTypes |> List.collect mentionedTypeParameters
        | GlueType.NamedTupleType namedTuple -> mentionedTypeParameters namedTuple.Type
        | GlueType.IndexedAccessType indexedAccess ->
            mentionedTypeParameters indexedAccess.ObjectType
            @ mentionedTypeParameters indexedAccess.IndexType
        | GlueType.FunctionType functionType ->
            mentionedTypeParameters functionType.Type
            @ (functionType.Parameters
               |> List.collect (fun parameter -> mentionedTypeParameters parameter.Type))
        | _ -> []

    let rec substitute (substitutions: Map<string, GlueType>) (glueType: GlueType) : GlueType =
        let substitute = substitute substitutions

        match glueType with
        | GlueType.TypeParameter name ->
            match Map.tryFind name substitutions with
            | Some replacement -> replacement
            | None -> glueType
        // `this` can't name a type parameter, it is the key of the `this` type
        | GlueType.ThisType _ -> Map.tryFind "this" substitutions |> Option.defaultValue glueType
        | GlueType.TypeReference typeReference ->
            GlueType.TypeReference
                { typeReference with
                    TypeArguments = typeReference.TypeArguments |> List.map substitute
                }
        | GlueType.Union(GlueTypeUnion cases) ->
            GlueType.Union(GlueTypeUnion(cases |> List.map substitute))
        | GlueType.Array elementType -> GlueType.Array(substitute elementType)
        | GlueType.ReadOnly innerType -> GlueType.ReadOnly(substitute innerType)
        | GlueType.OptionalType innerType -> GlueType.OptionalType(substitute innerType)
        | GlueType.TupleType elements -> GlueType.TupleType(elements |> List.map substitute)
        | GlueType.NamedTupleType namedTuple ->
            GlueType.NamedTupleType
                { namedTuple with
                    Type = substitute namedTuple.Type
                }
        | GlueType.FunctionType functionType ->
            GlueType.FunctionType
                { functionType with
                    Parameters =
                        functionType.Parameters |> List.map (substituteParameter substitutions)
                    Type = substitute functionType.Type
                    // The enclosing type parameters of the delegate follow the substitution,
                    // `On -> HTMLElementTagNameMap[K][]` brings `K`
                    TypeParameters =
                        functionType.TypeParameters
                        |> List.collect (fun typeParameter ->
                            match Map.tryFind typeParameter.Name substitutions with
                            | None -> [ typeParameter ]
                            | Some replacement ->
                                mentionedTypeParameters replacement
                                |> List.map (fun name ->
                                    {
                                        Name = name
                                        Constraint = None
                                        Default = None
                                    }
                                )
                        )
                        |> List.distinctBy _.Name
                }
        | GlueType.ConditionalType conditionalType ->
            GlueType.ConditionalType
                {
                    CheckType = substitute conditionalType.CheckType
                    ExtendsType = substitute conditionalType.ExtendsType
                    TrueType = substitute conditionalType.TrueType
                    FalseType = substitute conditionalType.FalseType
                    Inferred = conditionalType.Inferred
                }
        | GlueType.KeyOf innerType -> GlueType.KeyOf(substitute innerType)
        | GlueType.IndexedAccessType indexedAccess ->
            GlueType.IndexedAccessType
                {
                    ObjectType = substitute indexedAccess.ObjectType
                    IndexType = substitute indexedAccess.IndexType
                }
        | GlueType.IntersectionType members ->
            GlueType.IntersectionType(members |> List.map (substituteMember substitutions))
        | GlueType.IntersectionOfReferences({ Id = None } as intersection) ->
            GlueType.IntersectionOfReferences
                { intersection with
                    References = intersection.References |> List.map substitute
                }
        | GlueType.TypeLiteral typeLiteral ->
            GlueType.TypeLiteral
                { typeLiteral with
                    Members = typeLiteral.Members |> List.map (substituteMember substitutions)
                }
        | _ -> glueType

    and substituteParameter (substitutions: Map<string, GlueType>) (parameter: GlueParameter) =
        { parameter with
            Type = substitute substitutions parameter.Type
        }

    and substituteMember
        (substitutions: Map<string, GlueType>)
        (glueMember: GlueMember)
        : GlueMember
        =
        let substitute = substitute substitutions
        let parameters = List.map (substituteParameter substitutions)

        match glueMember with
        | GlueMember.Property info ->
            GlueMember.Property
                { info with
                    Type = substitute info.Type
                }
        | GlueMember.Method info ->
            GlueMember.Method
                { info with
                    Parameters = parameters info.Parameters
                    Type = substitute info.Type
                }
        | GlueMember.MethodSignature info ->
            GlueMember.MethodSignature
                { info with
                    Parameters = parameters info.Parameters
                    Type = substitute info.Type
                }
        | GlueMember.GetAccessor info ->
            GlueMember.GetAccessor
                { info with
                    Type = substitute info.Type
                }
        | GlueMember.SetAccessor info ->
            GlueMember.SetAccessor
                { info with
                    ArgumentType = substitute info.ArgumentType
                }
        | GlueMember.CallSignature info ->
            GlueMember.CallSignature
                { info with
                    Parameters = parameters info.Parameters
                    Type = substitute info.Type
                }
        | GlueMember.IndexSignature info ->
            GlueMember.IndexSignature
                { info with
                    Parameters = parameters info.Parameters
                    Type = substitute info.Type
                }
        | GlueMember.ConstructSignature info ->
            GlueMember.ConstructSignature
                { info with
                    Parameters = parameters info.Parameters
                    Type = substitute info.Type
                }

    /// The type arguments of a reference by the name of the type parameters they stand for
    let ofTypeArguments
        (typeParameters: GlueTypeParameter list)
        (typeArguments: GlueType list)
        : Map<string, GlueType>
        =
        let substitutions =
            typeParameters
            |> List.mapi (fun index typeParameter ->
                let argument =
                    typeArguments
                    |> List.tryItem index
                    |> Option.orElse typeParameter.Default
                    |> Option.defaultValue (GlueType.Primitive GluePrimitive.Any)

                typeParameter.Name, argument
            )
            |> Map.ofList

        // `T = Response<ResBody>`: a default mentions the earlier type parameters
        substitutions |> Map.map (fun _ argument -> substitute substitutions argument)
