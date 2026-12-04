module rec Glutinum.Converter.FSharpAST

open TypeScript

type FSharpCommentParam = { Name: string; Content: string }

type FSharpCommentTypeParam = { TypeName: string; Content: string }

[<RequireQualifiedAccess>]
type FSharpXmlDoc =
    | Summary of string list
    | Param of FSharpCommentParam
    | Returns of string
    | Remarks of string
    | DefaultValue of string
    | Example of string
    | TypeParam of FSharpCommentTypeParam

[<RequireQualifiedAccess>]
type FSharpLiteral =
    | String of string
    | Int of int
    | Float of float
    | Bool of bool
    | Null

type FSharpEnumCase = { Name: string; Value: FSharpLiteral }

[<RequireQualifiedAccess>]
type FSharpEnumType =
    | String
    | Numeric
    | Unknown // or Mixed?

type FSharpEnum =
    {
        Name: string
        Cases: FSharpEnumCase list
    }

    member this.Type =
        let isString =
            this.Cases
            |> List.forall (fun c ->
                match c.Value with
                | FSharpLiteral.String _ -> true
                | FSharpLiteral.Float _
                | FSharpLiteral.Int _
                | FSharpLiteral.Bool _
                | FSharpLiteral.Null -> false
            )

        let isNumeric =
            this.Cases
            |> List.forall (fun c ->
                match c.Value with
                | FSharpLiteral.String _
                | FSharpLiteral.Bool _ -> false
                | FSharpLiteral.Float _
                | FSharpLiteral.Int _
                | FSharpLiteral.Null -> true
            )

        if isNumeric then
            FSharpEnumType.Numeric
        elif isString then
            FSharpEnumType.String
        else
            FSharpEnumType.Unknown

type FSharpUnionCaseNamed =
    {
        Attributes: FSharpAttribute list
        Name: string
    }

[<RequireQualifiedAccess>]
type FSharpUnionCase =
    | Named of FSharpUnionCaseNamed
    | Typed of FSharpType
    /// <summary>
    /// Generates <c>| name of typ</c> case.
    /// </summary>
    | Field of name: string * typ: FSharpType
    /// <summary>
    /// Generates <c>| name of field1: typ1 * field2: typ2</c> case.
    /// </summary>
    | NamedFields of info: FSharpUnionCaseNamed * fields: (string * FSharpType) list

/// `static member inline A: Mixed = Mixed.String "a"`
type FSharpUnionConstant =
    {
        Name: string
        Case: string
        Value: string
    }

type FSharpUnion =
    {
        Attributes: FSharpAttribute list
        Name: string
        Cases: FSharpUnionCase list
        IsOptional: bool
        TypeParameters: FSharpTypeParameter list
        Constants: FSharpUnionConstant list
        /// The case types given an `op_Implicit`, one per type once the aliases are resolved, set by `Merge`
        Conversions: FSharpType list
    }

type FSharpModule =
    {
        Name: string
        IsRecursive: bool
        /// JavaScript module the members of this F# module are imported from, in package mode
        ImportSpecifier: string option
        Types: FSharpType list
    }

[<RequireQualifiedAccess>]
type FSharpAccessor =
    | ReadOnly
    | WriteOnly
    | ReadWrite

[<RequireQualifiedAccess>]
type FSharpAccessibility =
    | Public
    | Private
    | Protected

[<RequireQualifiedAccess>]
type FSharpAttribute =
    | Text of string
    /// <summary>
    /// Generates <c>[&lt;Emit("$0($1...)")&gt;]</c> attribute.
    /// </summary>
    | EmitSelfInvoke
    /// <summary>
    /// Generates <c>[&lt;Emit("$0")&gt;]</c> attribute.
    /// </summary>
    | EmitSelf
    /// <summary>
    /// Generates <c>[&lt;Import(selector, from)&gt;]</c> attribute.
    /// </summary>
    | Import of selector: string * from: string
    /// <summary>
    /// Generates <c>[&lt;ImportAll(moduleName)&gt;]</c> attribute.
    /// </summary>
    | ImportAll of moduleName: string
    /// <summary>
    /// Generates <c>[&lt;ImportDefault(moduleName)&gt;]</c> attribute.
    /// </summary>
    | ImportDefault of moduleName: string
    | Erase
    /// <summary>
    /// Generates <c>[&lt;Erase(caseRules)&gt;]</c> attribute.
    /// </summary>
    | EraseWithCaseRules of Fable.Core.CaseRules
    /// <summary>
    /// Generates <c>[&lt;TypeScriptTaggedUnion(tagName, caseRules)&gt;]</c> attribute.
    /// </summary>
    | TypeScriptTaggedUnion of tagName: string * caseRules: Fable.Core.CaseRules
    | AbstractClass
    | AllowNullLiteral
    | AllowOverloadOnReturnType
    | Obsolete of string option
    | StringEnum of Fable.Core.CaseRules
    | CompiledName of string
    /// <summary>
    /// Generates <c>[&lt;CompiledValue(value)&gt;]</c> attribute.
    ///
    /// Used on a <c>StringEnum</c> case to emit a raw value (e.g. a boolean)
    /// instead of the case name as a string.
    /// </summary>
    | CompiledValue of FSharpLiteral
    | RequireQualifiedAccess
    | EmitConstructor
    /// <summary>
    /// Generates <c>[&lt;Emit("new $0.className($1...)")&gt;]"</c> attribute.
    /// </summary>
    | EmitMacroConstructor of className: string
    /// <summary>
    /// Generates <c>[&lt;Emit("$0($1...)")&gt;]</c> attribute.
    /// </summary>
    | EmitMacroInvoke of methodName: string
    /// <summary>
    /// Generates <c>[&lt;Emit("$0.{{propertyName}}")&gt;]</c> attribute.
    /// </summary>
    | EmitMacroProperty of propertyName: string
    | EmitIndexer
    /// <summary>
    /// Generates <c>[&lt;Global&gt;]</c>, or <c>[&lt;Global("name")&gt;]</c> for a global of that name
    /// </summary>
    | Global of name: string option
    | ParamObject
    | ParamArray
    | Interface
    | AutoOpen

type FSharpParameter =
    {
        Attributes: FSharpAttribute list
        Name: string
        IsOptional: bool
        Type: FSharpType
        // During the transform process, we need access to information hosted on GlueMember
        // so for now we keep a reference the complete item and not just the wanted information
        // Can be revisited later if needed
        OriginalGlueMember: GlueAST.GlueMember option
    }

[<RequireQualifiedAccess>]
type FSharpMemberInfoBody =
    | NativeOnly
    | JavaScriptStaticProperty

type FSharpMemberInfo =
    {
        Attributes: FSharpAttribute list
        Name: string
        OriginalName: string
        TypeParameters: FSharpTypeParameter list
        Parameters: FSharpParameter list
        Type: FSharpType
        IsOptional: bool
        IsStatic: bool
        Accessor: FSharpAccessor option
        Accessibility: FSharpAccessibility
        XmlDoc: FSharpXmlDoc list
        Body: FSharpMemberInfoBody
    }

type FSharpStaticMemberInfo =
    {
        Attributes: FSharpAttribute list
        Name: string
        // We need the original because we emit actual JavaScript code
        // for interface static members.
        OriginalName: string
        TypeParameters: FSharpTypeParameter list
        Parameters: FSharpParameter list
        Type: FSharpType
        IsOptional: bool
        Accessor: FSharpAccessor option
        Accessibility: FSharpAccessibility
        XmlDoc: FSharpXmlDoc list
    }

[<RequireQualifiedAccess>]
type FSharpMember =
    | Method of FSharpMemberInfo
    | Property of FSharpMemberInfo
    /// <summary>
    /// Special case for static members used, when generating a static interface
    /// binding on a class.
    ///
    /// For binding a static method of a class, we need to generate the body of the
    /// method so instead of trying to hack our way via the standard method binding
    /// we use this special case.
    /// See: https://github.com/glutinum-org/cli/issues/60
    /// </summary>
    | StaticMember of FSharpStaticMemberInfo

type FSharpInterface =
    {
        Attributes: FSharpAttribute list
        Name: string
        XmlDoc: FSharpXmlDoc list
        // We need the original because we emit actual JavaScript code
        // for interface static members.
        OriginalName: string
        TypeParameters: FSharpTypeParameter list
        Members: FSharpMember list
        Inheritance: FSharpType list
    }

type FSharpExplicitField =
    {
        Name: string
        XmlDoc: FSharpXmlDoc list
        Type: FSharpType
        Accessor: FSharpAccessor option
    }

type FSharpConstructor =
    {
        Parameters: FSharpParameter list
        Attributes: FSharpAttribute list
        Accessibility: FSharpAccessibility
    }

type FSharpClass =
    {
        Attributes: FSharpAttribute list
        XmlDoc: FSharpXmlDoc list
        Name: string
        TypeParameters: FSharpTypeParameter list
        PrimaryConstructor: FSharpConstructor
        SecondaryConstructors: FSharpConstructor list
        ExplicitFields: FSharpExplicitField list
    }

type FSharpMapped =
    {
        Name: string
        TypeParameters: FSharpTypeParameter list
    }

[<RequireQualifiedAccess>]
type FSharpPrimitive =
    | String
    | Int
    | Float
    | Bool
    | Unit
    | Number
    | Null
    | BigInt

type FSharpTypeParameterInfo =
    {
        Name: string
        Constraint: FSharpType option
        Default: FSharpType option
    }

    static member Create(name: string, ?constraint_: FSharpType, ?default_: FSharpType) =
        {
            Name = name
            Constraint = constraint_
            Default = default_
        }

[<RequireQualifiedAccess>]
type FSharpTypeParameter =
    | FSharpType of FSharpType
    | FSharpTypeParameter of FSharpTypeParameterInfo

type FSharpTypeAlias =
    {
        Attributes: FSharpAttribute list
        Name: string
        XmlDoc: FSharpXmlDoc list
        Type: FSharpType
        TypeParameters: FSharpTypeParameter list
    }

type FSharpTypeReference =
    {
        Name: string
        FullName: string
        /// F# modules qualifying the reference in package mode, empty otherwise
        ModulePath: string list
        TypeArguments: FSharpType list
        Type: FSharpType
    }

type FSharpFunctionType =
    {
        Parameters: FSharpParameter list
        ReturnType: FSharpType
    }

type FSharpSingleErasedCaseUnion =
    {
        Attributes: FSharpAttribute list
        Name: string
        XmlDoc: FSharpXmlDoc list
        TypeParameter: FSharpTypeParameter
    }

type FSharpThisType =
    {
        Name: string
        TypeParameters: FSharpTypeParameter list
    }

[<RequireQualifiedAccess>]
type FSharpJSApi = ReadonlyArray of FSharpType

type FSharpDelegate =
    {
        XmlDoc: FSharpXmlDoc list
        Name: string
        TypeParameters: FSharpTypeParameter list
        Parameters: FSharpParameter list
        ReturnType: FSharpType
    }

/// Calls the delegate typed property of the same name, F# 9 resolves the member and the property
type FSharpDelegateExtension =
    {
        Name: string
        Parameters: FSharpParameter list
        ReturnType: FSharpType
    }

/// `type Foo with` in an `[<AutoOpen>]` module, visible wherever `Foo` is
type FSharpTypeExtension =
    {
        ModuleName: string
        TargetName: string
        TypeParameters: FSharpTypeParameter list
        Members: FSharpDelegateExtension list
    }

[<RequireQualifiedAccess>]
type FSharpType =
    | Enum of FSharpEnum
    | Union of FSharpUnion
    // This is not a real FSharpType, but allows to represent a single case union
    // which are used to represent some special cases from TypeScript:
    // [<Erase>]
    // type Test<'T> =
    //     | Test of 'T
    //
    //     member inline this.Value =
    //         let (Test.Test v) = this
    //         v
    | SingleErasedCaseUnion of FSharpSingleErasedCaseUnion
    | Option of FSharpType
    | Module of FSharpModule
    | Interface of FSharpInterface
    | Unsupported of Ts.SyntaxKind
    | Mapped of FSharpMapped
    | Primitive of FSharpPrimitive
    | TypeAlias of FSharpTypeAlias
    | Discard
    | TypeReference of FSharpTypeReference
    | Tuple of FSharpType list
    | TypeParameter of string
    | ResizeArray of FSharpType
    | ThisType of FSharpThisType
    | Function of FSharpFunctionType
    | Class of FSharpClass
    | Object
    | JSApi of FSharpJSApi
    | Delegate of FSharpDelegate
    | TypeExtension of FSharpTypeExtension

/// The child types a traversal descends into: the arguments of a reference, the element of an
/// option, an array or a tuple, the cases of a union and the signature of a function
module FSharpType =

    let mapChildren (f: FSharpType -> FSharpType) (typ: FSharpType) : FSharpType =
        match typ with
        | FSharpType.TypeReference typeReference ->
            { typeReference with
                TypeArguments = typeReference.TypeArguments |> List.map f
            }
            |> FSharpType.TypeReference
        | FSharpType.Option inner -> FSharpType.Option(f inner)
        | FSharpType.ResizeArray inner -> FSharpType.ResizeArray(f inner)
        | FSharpType.JSApi(FSharpJSApi.ReadonlyArray inner) ->
            FSharpType.JSApi(FSharpJSApi.ReadonlyArray(f inner))
        | FSharpType.Tuple elements -> FSharpType.Tuple(elements |> List.map f)
        | FSharpType.Union unionInfo ->
            { unionInfo with
                Cases =
                    unionInfo.Cases
                    |> List.map (
                        function
                        | FSharpUnionCase.Typed inner -> FSharpUnionCase.Typed(f inner)
                        | FSharpUnionCase.Field(name, inner) -> FSharpUnionCase.Field(name, f inner)
                        | case -> case
                    )
            }
            |> FSharpType.Union
        | FSharpType.Function functionType ->
            { functionType with
                Parameters =
                    functionType.Parameters
                    |> List.map (fun parameter ->
                        { parameter with
                            Type = f parameter.Type
                        }
                    )
                ReturnType = f functionType.ReturnType
            }
            |> FSharpType.Function
        | typ -> typ

    /// The return type of a function comes before its parameters
    let children (typ: FSharpType) : FSharpType list =
        match typ with
        | FSharpType.TypeReference typeReference -> typeReference.TypeArguments
        | FSharpType.Option inner
        | FSharpType.ResizeArray inner
        | FSharpType.JSApi(FSharpJSApi.ReadonlyArray inner) -> [ inner ]
        | FSharpType.Tuple elements -> elements
        | FSharpType.Union unionInfo ->
            unionInfo.Cases
            |> List.choose (
                function
                | FSharpUnionCase.Typed inner
                | FSharpUnionCase.Field(_, inner) -> Some inner
                | _ -> None
            )
        | FSharpType.Function functionType ->
            functionType.ReturnType :: (functionType.Parameters |> List.map _.Type)
        | _ -> []
