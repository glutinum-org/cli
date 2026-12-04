module Glutinum.Converter.Merge

open Fable.Core
open Glutinum.Converter.FSharpAST
open System.Collections.Generic

/// The type aliases of the output, two references are the same type when they alias the same one
type Aliases =
    {
        /// The parameterless aliases by their full path, an overload taking `PlusToken` is the
        /// one taking `MinusToken` when both alias the same type
        Targets: Map<string, FSharpType>
        /// The generic aliases by their full path and arity: `RequestHandler<obj>` is
        /// `RequestHandler<obj, obj, obj, ParsedQs, obj>` once its defaults are applied
        Generic: Map<string, string list * FSharpType>
    }

    static member Empty =
        {
            Targets = Map.empty
            Generic = Map.empty
        }

// `type Handler<'P> = Handler<'P, obj>` names its own module, the target gets the path
let private aliasTarget (path: string list) (target: FSharpType) =
    match target with
    | FSharpType.Mapped mappedInfo ->
        {
            Name = mappedInfo.Name
            FullName = ""
            ModulePath = path
            TypeArguments =
                mappedInfo.TypeParameters
                |> List.map (
                    function
                    | FSharpTypeParameter.FSharpType typ -> typ
                    | FSharpTypeParameter.FSharpTypeParameter info ->
                        FSharpType.TypeParameter info.Name
                )
            Type = FSharpType.Discard
        }
        |> FSharpType.TypeReference
    | target -> target

let rec private collectAliases
    (aliasTargets: Dictionary<string, FSharpType>)
    (genericAliasTargets: Dictionary<string, string list * FSharpType>)
    (path: string list)
    (types: FSharpType list)
    =
    for typ in types do
        match typ with
        | FSharpType.TypeAlias {
                                   Name = name
                                   TypeParameters = []
                                   Type = target
                               } ->
            let target = aliasTarget path target
            aliasTargets.[String.concat "." (path @ [ name ])] <- target
            // A reference from the alias' own module has no module path
            if not (aliasTargets.ContainsKey name) then
                aliasTargets.[name] <- target
        | FSharpType.TypeAlias {
                                   Name = name
                                   TypeParameters = typeParameters
                                   Type = target
                               } ->
            let names =
                typeParameters
                |> List.choose (
                    function
                    | FSharpTypeParameter.FSharpTypeParameter info -> Some info.Name
                    | FSharpTypeParameter.FSharpType _ -> None
                )

            let target = aliasTarget path target

            let arity = string names.Length

            genericAliasTargets.[String.concat "." (path @ [ name ]) + "`" + arity] <-
                (names, target)

            if not (genericAliasTargets.ContainsKey(name + "`" + arity)) then
                genericAliasTargets.[name + "`" + arity] <- (names, target)
        | FSharpType.Module moduleInfo ->
            collectAliases
                aliasTargets
                genericAliasTargets
                (path @ [ moduleInfo.Name ])
                moduleInfo.Types
        | _ -> ()

/// The aliases the types declare
let aliasesOf (types: FSharpType list) : Aliases =
    let aliasTargets = Dictionary<string, FSharpType>()
    let genericAliasTargets = Dictionary<string, string list * FSharpType>()
    collectAliases aliasTargets genericAliasTargets [] types

    {
        Targets = aliasTargets |> Seq.map (fun (KeyValue(key, value)) -> key, value) |> Map.ofSeq
        Generic =
            genericAliasTargets
            |> Seq.map (fun (KeyValue(key, value)) -> key, value)
            |> Map.ofSeq
    }

let rec private substitute (substitutions: Map<string, FSharpType>) (typ: FSharpType) : FSharpType =
    match typ with
    | FSharpType.TypeParameter name ->
        match Map.tryFind name substitutions with
        | Some typ -> typ
        | None -> typ
    | typ -> FSharpType.mapChildren (substitute substitutions) typ

let private tryGenericAliasTarget
    (aliases: Aliases)
    (typeReference: FSharpTypeReference)
    : FSharpType option
    =
    let arity = "`" + string typeReference.TypeArguments.Length

    let key =
        String.concat "." (typeReference.ModulePath @ [ typeReference.Name ]) + arity

    let found =
        match aliases.Generic.TryFind key with
        | Some found -> Some found
        | None when typeReference.ModulePath.IsEmpty ->
            aliases.Generic.TryFind(typeReference.Name + arity)
        | None -> None

    found
    |> Option.map (fun (names, target) ->
        let substitutions = List.zip names typeReference.TypeArguments |> Map.ofList
        substitute substitutions target
    )

/// The type a reference to an alias stands for, a reference from the alias' own module has no
/// module path
let private tryAliasTarget (aliases: Aliases) (typeReference: FSharpTypeReference) =
    if not typeReference.TypeArguments.IsEmpty then
        tryGenericAliasTarget aliases typeReference
    else
        let fullPath = String.concat "." (typeReference.ModulePath @ [ typeReference.Name ])

        match aliases.Targets.TryFind fullPath with
        | Some target -> Some target
        | None when typeReference.ModulePath.IsEmpty -> aliases.Targets.TryFind typeReference.Name
        | None -> None

let private (|AliasTarget|_|) (aliases: Aliases) (typ: FSharpType) =
    match typ with
    | FSharpType.TypeReference typeReference -> tryAliasTarget aliases typeReference
    | _ -> None

// Two references to the same type differ by their `FullName` (`SyntaxKind.A` vs `SyntaxKind.B`)
let rec private signatureTypeAt (aliases: Aliases) (depth: int) (typ: FSharpType) : FSharpType =
    let signatureType = signatureTypeAt aliases (depth + 1)

    match typ with
    // An alias of an alias is followed up to a depth, a cycle would not end
    | AliasTarget aliases target when depth < 8 -> signatureType target
    // `Boolean`, `Number` and `String` of the library are mapped to the names of the primitives,
    // `number` and `float` both print `float`
    | FSharpType.TypeReference {
                                   Name = "bool"
                                   ModulePath = []
                                   TypeArguments = []
                               } -> FSharpType.Primitive FSharpPrimitive.Bool
    | FSharpType.Primitive FSharpPrimitive.Number
    | FSharpType.TypeReference {
                                   Name = "float"
                                   ModulePath = []
                                   TypeArguments = []
                               } -> FSharpType.Primitive FSharpPrimitive.Float
    | FSharpType.TypeReference {
                                   Name = "string"
                                   ModulePath = []
                                   TypeArguments = []
                               } -> FSharpType.Primitive FSharpPrimitive.String
    // `T[]` is `FSharpType.ResizeArray`, `Array<T>` a reference to it
    | FSharpType.TypeReference {
                                   Name = "ResizeArray"
                                   TypeArguments = [ typeArgument ]
                               } -> FSharpType.ResizeArray(signatureType typeArgument)
    | FSharpType.TypeReference typeReference ->
        { typeReference with
            // Both are `TypedArray<byte>` in Fable.Core
            Name =
                if typeReference.Name = "JS.Uint8ClampedArray" then
                    "JS.Uint8Array"
                else
                    typeReference.Name
            FullName = ""
            TypeArguments = typeReference.TypeArguments |> List.map signatureType
            Type = FSharpType.Discard
        }
        |> FSharpType.TypeReference
    // The member a parameter came from is not part of the signature
    | FSharpType.Function functionType ->
        { functionType with
            Parameters =
                functionType.Parameters
                |> List.map (fun parameter ->
                    { parameter with
                        Type = signatureType parameter.Type
                        OriginalGlueMember = None
                    }
                )
            ReturnType = signatureType functionType.ReturnType
        }
        |> FSharpType.Function
    // `any` and `object` are both `obj`
    | FSharpType.Primitive FSharpPrimitive.Null -> FSharpType.Object
    | typ -> FSharpType.mapChildren signatureType typ

let signatureType (aliases: Aliases) (typ: FSharpType) : FSharpType = signatureTypeAt aliases 0 typ

// `path: 'R * 'S` and `path: 'Rb * 'S` are the same overload for F#
let rec private canonicalTypeParameters
    (erased: Set<string>)
    (names: Dictionary<string, string>)
    (typ: FSharpType)
    =
    let canonical = canonicalTypeParameters erased names

    match typ with
    // F# erases a type parameter used by the parameters, `f<'T>(x: 'T)` and `f(x: obj)`
    // are one member for it
    | FSharpType.TypeParameter name when erased.Contains name -> FSharpType.Object
    | FSharpType.TypeParameter name ->
        match names.TryGetValue name with
        | true, canonicalName -> FSharpType.TypeParameter canonicalName
        | false, _ ->
            let canonicalName = $"T{names.Count}"
            names.[name] <- canonicalName
            FSharpType.TypeParameter canonicalName
    | typ -> FSharpType.mapChildren canonical typ

let parametersSignatureWith
    (aliases: Aliases)
    (erased: Set<string>)
    (parameters: FSharpParameter list)
    =
    let names = Dictionary<string, string>()

    parameters
    |> List.map (fun parameter ->
        signatureType aliases parameter.Type |> canonicalTypeParameters erased names,
        parameter.IsOptional
    )

let parametersSignature (aliases: Aliases) (parameters: FSharpParameter list) =
    parametersSignatureWith aliases Set.empty parameters

// `querySelector<'E>(string)` and `querySelector(string)` are two overloads, `get<'R>(path: 'R)`
// and `get(path: 'R)` are the same one
let private distinguishableTypeParameters
    (typeParameters: FSharpTypeParameter list)
    (parameters: FSharpParameter list)
    =
    let rec namesOf (typ: FSharpType) =
        match typ with
        | FSharpType.TypeParameter name -> [ name ]
        | typ -> FSharpType.children typ |> List.collect namesOf

    let mentioned =
        parameters |> List.collect (fun parameter -> namesOf parameter.Type) |> set

    typeParameters
    |> List.filter (
        function
        | FSharpTypeParameter.FSharpTypeParameter info -> not (mentioned.Contains info.Name)
        | FSharpTypeParameter.FSharpType _ -> true
    )
    |> List.length

/// The names a member binds itself, F# erases them from the signature it compares
let private ownTypeParameterNames (typeParameters: FSharpTypeParameter list) =
    typeParameters
    |> List.choose (
        function
        | FSharpTypeParameter.FSharpTypeParameter info -> Some info.Name
        | FSharpTypeParameter.FSharpType _ -> None
    )
    |> set

/// The key ignores optionality, `?value: 'T` and `value: 'T option` are one signature for F#
let private withoutOption (typ: FSharpType) =
    match typ with
    | FSharpType.Option inner -> inner
    | typ -> typ

let private signatureKey
    (aliases: Aliases)
    (typeParameters: FSharpTypeParameter list)
    (parameters: FSharpParameter list)
    =
    let erased = ownTypeParameterNames typeParameters

    distinguishableTypeParameters typeParameters parameters,
    parametersSignatureWith aliases erased parameters
    |> List.map (fst >> withoutOption)

/// Overloads only differing by their parameter names are the same member for F#
/// `jsPDF(?options)` and `jsPDF(?orientation, ?unit)`: F# can't pick one for `jsPDF ()`,
/// a parameterless overload is added
let private withParameterlessOverloads (members: FSharpMember list) : FSharpMember list =
    let isAllOptional (parameters: FSharpParameter list) =
        not parameters.IsEmpty && parameters |> List.forall _.IsOptional

    let name (fsharpMember: FSharpMember) =
        match fsharpMember with
        | FSharpMember.Method info ->
            Some(info.Name, info.IsStatic, isAllOptional info.Parameters, info.Parameters.IsEmpty)
        | FSharpMember.StaticMember info ->
            Some(info.Name, true, isAllOptional info.Parameters, info.Parameters.IsEmpty)
        | FSharpMember.Property _ -> None

    let ambiguous =
        members
        |> List.choose name
        |> List.groupBy (fun (name, isStatic, _, _) -> name, isStatic)
        |> List.filter (fun (_, group) ->
            (group |> List.filter (fun (_, _, allOptional, _) -> allOptional) |> List.length)
            >= 2
            && not (group |> List.exists (fun (_, _, _, isEmpty) -> isEmpty))
        )
        |> List.map fst
        |> set

    if ambiguous.IsEmpty then
        members
    else
        // `f<'P>(?x): T<'P>` and `f(?x): T<obj>`: `f ()` copies the non-generic one
        let preferred =
            members
            |> List.indexed
            |> List.choose (fun (index, fsharpMember) ->
                match fsharpMember with
                | FSharpMember.Method info when
                    ambiguous.Contains(info.Name, info.IsStatic) && isAllOptional info.Parameters
                    ->
                    Some((info.Name, info.IsStatic), (info.TypeParameters.IsEmpty, index))
                | FSharpMember.StaticMember info when
                    ambiguous.Contains(info.Name, true) && isAllOptional info.Parameters
                    ->
                    Some((info.Name, true), (info.TypeParameters.IsEmpty, index))
                | _ -> None
            )
            |> List.groupBy fst
            |> List.map (fun (_, group) ->
                group
                |> List.map snd
                |> List.sortBy (fun (isNonGeneric, index) -> not isNonGeneric, index)
                |> List.head
                |> snd
            )
            |> set

        members
        |> List.indexed
        |> List.collect (fun (index, fsharpMember) ->
            match fsharpMember with
            | FSharpMember.Method info when preferred.Contains index ->
                [
                    fsharpMember
                    FSharpMember.Method
                        { info with
                            Parameters = []
                            TypeParameters = []
                        }
                ]
            | FSharpMember.StaticMember info when preferred.Contains index ->
                [
                    fsharpMember
                    FSharpMember.StaticMember
                        { info with
                            Parameters = []
                            TypeParameters = []
                        }
                ]
            | _ -> [ fsharpMember ]
        )

/// `log(value, ?prefix)` takes every call `log(value, ?prefix, ?time)` takes, F# can't choose
/// between them when the trailing parameters are left out
let private withoutSubsumedOverloads
    (aliases: Aliases)
    (members: FSharpMember list)
    : FSharpMember list
    =
    let ids =
        System.Collections.Generic.Dictionary<FSharpType, int>(HashIdentity.Structural)

    let idOf (typ: FSharpType) =
        match ids.TryGetValue typ with
        | true, id -> id
        | false, _ ->
            let id = ids.Count
            ids.[typ] <- id
            id

    // `Create(value: U2<float, string>)` of ES5 and `Create(value: U3<float, string, Date>)` of
    // ES2015: a string converts to both, F# can't rank them (FS0041)
    let caseTypes (typ: FSharpType) =
        let typ =
            match typ with
            | FSharpType.Option inner -> inner
            | typ -> typ

        match typ with
        | FSharpType.Union unionInfo when
            unionInfo.Cases
            |> List.forall (
                function
                | FSharpUnionCase.Typed _ -> true
                | _ -> false
            )
            ->
            unionInfo.Cases
            |> List.choose (
                function
                | FSharpUnionCase.Typed typ -> Some(idOf typ)
                | _ -> None
            )
            |> set
        | typ -> Set.singleton (idOf typ)

    let signatureOf (fsharpMember: FSharpMember) =
        let make key typeParameters parameters returnType =
            let parameters: (FSharpType * bool) list = parametersSignature aliases parameters

            Some(
                (key, typeParameters, returnType),
                parameters
                |> List.map (fun (typ, isOptional) -> idOf typ, isOptional)
                |> Array.ofList,
                parameters |> List.map (fst >> caseTypes) |> Array.ofList
            )

        match fsharpMember with
        | FSharpMember.Method info ->
            make (info.Name, true, info.IsStatic) info.TypeParameters info.Parameters info.Type
        | FSharpMember.StaticMember info ->
            make (info.Name, false, true) info.TypeParameters info.Parameters info.Type
        | FSharpMember.Property _ -> None

    let subsumes (longer: (int * bool)[]) (shorter: (int * bool)[]) =
        longer.Length > shorter.Length
        // A call the shorter accepts is a call the longer accepts
        && Seq.forall
            (fun index ->
                let longType, longIsOptional = longer.[index]
                let shortType, shortIsOptional = shorter.[index]
                longType = shortType && (not shortIsOptional || longIsOptional)
            )
            (seq { 0 .. shorter.Length - 1 })
        && Seq.forall
            (fun index -> snd longer.[index])
            (seq { shorter.Length .. longer.Length - 1 })

    let widens
        (wideParameters: (int * bool)[], wideCases: Set<int>[])
        (narrowParameters: (int * bool)[], narrowCases: Set<int>[])
        =
        wideParameters.Length = narrowParameters.Length
        && wideParameters <> narrowParameters
        && Seq.forall
            (fun index ->
                Set.isSubset narrowCases.[index] wideCases.[index]
                && (not (snd narrowParameters.[index]) || snd wideParameters.[index])
            )
            (seq { 0 .. wideParameters.Length - 1 })

    let signatures = members |> List.map signatureOf

    // Both relations need the same name, type parameters and return type
    let peersByKey =
        let peers =
            System.Collections.Generic.Dictionary<_, ResizeArray<_>>(HashIdentity.Structural)

        for signature in signatures do
            match signature with
            | Some(groupKey, parameters, cases) ->
                match peers.TryGetValue groupKey with
                | true, group -> group.Add((parameters, cases))
                | false, _ -> peers.[groupKey] <- ResizeArray [ parameters, cases ]
            | None -> ()

        peers

    List.zip members signatures
    |> List.filter (fun (_, candidate) ->
        match candidate with
        | None -> true
        | Some(groupKey, parameters, cases) ->
            let peers = peersByKey.[groupKey]

            let subsumers =
                peers
                |> Seq.filter (fun (other, _) -> subsumes other parameters)
                |> Seq.truncate 2
                |> Seq.length

            // Two overloads accepting the same call are ambiguous, the shorter one resolves it
            if subsumers = 1 then
                false
            else
                not (peers |> Seq.exists (fun other -> widens other (parameters, cases)))
    )
    |> List.map fst

let private withUnderscoreSuffix (name: string) =
    if name.StartsWith "``" && name.EndsWith "``" then
        name.Substring(0, name.Length - 2) + "_``"
    else
        name + "_"

let rec private typeParameterNames (typ: FSharpType) : string list =
    match typ with
    | FSharpType.TypeParameter name -> [ name ]
    | FSharpType.Mapped mapped when mapped.Name.StartsWith "'" -> [ mapped.Name.Substring 1 ]
    | typ -> FSharpType.children typ |> List.collect typeParameterNames

/// `resolve(hostname, rrtype: "MX"): Promise<MxRecord[]>` next to
/// `resolve(hostname, rrtype: "SOA"): Promise<SoaRecord>`, the same call once the literals are erased.
/// With no expected type F# prefers the non-generic overload, the unused type parameter makes the
/// kept member that one
let private withReturnTypeOverloads (kept: FSharpMember) (group: FSharpMember list) =
    let callOf (fsharpMember: FSharpMember) =
        match fsharpMember with
        | FSharpMember.Method info -> Some(info.TypeParameters, info.Parameters, info.Type)
        | FSharpMember.StaticMember info -> Some(info.TypeParameters, info.Parameters, info.Type)
        | FSharpMember.Property _ -> None

    let parameterTypes (parameters: FSharpParameter list) = parameters |> List.map _.Type

    match callOf kept with
    | Some([], keptParameters, keptType) ->
        let others =
            group
            |> List.choose (fun fsharpMember ->
                match callOf fsharpMember with
                | Some(_, parameters, returnType) when
                    returnType <> keptType
                    && parameterTypes parameters = parameterTypes keptParameters
                    ->
                    Some(returnType, fsharpMember)
                | _ -> None
            )
            |> List.distinctBy fst

        if others.IsEmpty then
            [ kept ]
        else
            let used =
                keptType :: (others |> List.map fst) @ (keptParameters |> List.map _.Type)
                |> List.collect typeParameterNames
                |> set

            let typeParameter =
                Seq.initInfinite (fun index ->
                    if index = 0 then
                        "Overload"
                    else
                        $"Overload{index}"
                )
                |> Seq.find (used.Contains >> not)
                |> FSharpTypeParameterInfo.Create
                |> FSharpTypeParameter.FSharpTypeParameter

            let overload (isDefault: bool) (fsharpMember: FSharpMember) =
                let typeParameters (own: FSharpTypeParameter list) =
                    if isDefault || not own.IsEmpty then
                        own
                    else
                        [ typeParameter ]

                match fsharpMember with
                | FSharpMember.Method info ->
                    FSharpMember.Method
                        { info with
                            Attributes =
                                info.Attributes @ [ FSharpAttribute.AllowOverloadOnReturnType ]
                            TypeParameters = typeParameters info.TypeParameters
                        }
                | FSharpMember.StaticMember info ->
                    FSharpMember.StaticMember
                        { info with
                            Attributes =
                                info.Attributes @ [ FSharpAttribute.AllowOverloadOnReturnType ]
                            TypeParameters = typeParameters info.TypeParameters
                        }
                | fsharpMember -> fsharpMember

            overload true kept :: (others |> List.map (snd >> overload false))
    | _ -> [ kept ]

/// `distinctBySignature` runs again on members it already returned
let private withoutReturnTypeOverload (fsharpMember: FSharpMember) =
    let isReturnTypeOverload = List.contains FSharpAttribute.AllowOverloadOnReturnType

    let attributes = List.filter ((<>) FSharpAttribute.AllowOverloadOnReturnType)

    let mentioned
        (typeParameters: FSharpTypeParameter list)
        (parameters: FSharpParameter list)
        (returnType: FSharpType)
        =
        let names =
            returnType :: (parameters |> List.map _.Type)
            |> List.collect typeParameterNames
            |> set

        typeParameters
        |> List.filter (
            function
            | FSharpTypeParameter.FSharpTypeParameter info -> names.Contains info.Name
            | FSharpTypeParameter.FSharpType _ -> true
        )

    match fsharpMember with
    | FSharpMember.Method info when isReturnTypeOverload info.Attributes ->
        FSharpMember.Method
            { info with
                Attributes = attributes info.Attributes
                TypeParameters = mentioned info.TypeParameters info.Parameters info.Type
            }
    | FSharpMember.StaticMember info when isReturnTypeOverload info.Attributes ->
        FSharpMember.StaticMember
            { info with
                Attributes = attributes info.Attributes
                TypeParameters = mentioned info.TypeParameters info.Parameters info.Type
            }
    | fsharpMember -> fsharpMember

/// `string<'T>(): ZodString<'T>` next to `string<'Overload>(): ZodString<string>`: F# rejects
/// two members of the same name, parameters and type parameter count (FS0438)
let private withoutShadowedReturnTypeOverloads (members: FSharpMember list) =
    let keyOf (fsharpMember: FSharpMember) =
        match fsharpMember with
        | FSharpMember.Method info ->
            Some(
                (info.Name,
                 info.IsStatic,
                 info.TypeParameters.Length,
                 info.Parameters |> List.map _.Type),
                info.Attributes
            )
        | FSharpMember.StaticMember info ->
            Some(
                (info.Name, true, info.TypeParameters.Length, info.Parameters |> List.map _.Type),
                info.Attributes
            )
        | FSharpMember.Property _ -> None

    let isReturnTypeOverload = List.contains FSharpAttribute.AllowOverloadOnReturnType

    let declared =
        members
        |> List.choose keyOf
        |> List.filter (snd >> isReturnTypeOverload >> not)
        |> List.map fst
        |> set

    members
    |> List.filter (fun fsharpMember ->
        match keyOf fsharpMember with
        | Some(key, attributes) when isReturnTypeOverload attributes -> not (declared.Contains key)
        | _ -> true
    )

let distinctBySignature (aliases: Aliases) (members: FSharpMember list) : FSharpMember list =
    let members =
        members
        |> List.map withoutReturnTypeOverload
        |> withoutSubsumedOverloads aliases
        |> withParameterlessOverloads

    let methodNames =
        members
        |> List.choose (
            function
            | FSharpMember.Method info -> Some info.Name
            | _ -> None
        )
        |> set

    let instanceNames =
        members
        |> List.choose (
            function
            | FSharpMember.Method info when not info.IsStatic -> Some info.Name
            | FSharpMember.Property info when not info.IsStatic -> Some info.Name
            | _ -> None
        )
        |> set

    members
    |> List.map (
        function
        | FSharpMember.StaticMember info when instanceNames.Contains info.Name ->
            FSharpMember.StaticMember
                { info with
                    Name = withUnderscoreSuffix info.Name
                }
        | FSharpMember.Property info when info.IsStatic && instanceNames.Contains info.Name ->
            FSharpMember.Property
                { info with
                    Name = withUnderscoreSuffix info.Name
                }
        | fsharpMember -> fsharpMember
    )
    // `export declare const TimeSeriesScale` next to the class `TimeSeriesScale`
    |> List.filter (
        function
        | FSharpMember.Property info -> not (methodNames.Contains info.Name)
        | _ -> true
    )
    // `UTC(year, monthIndex)` merged with `UTC(year, monthIndex?)`: the parameters differ by their
    // optionality only, F# can't choose between them and the more permissive one takes both calls
    |> List.groupBy (
        function
        | FSharpMember.Method info ->
            let arity, signature = signatureKey aliases info.TypeParameters info.Parameters
            Choice1Of3(info.Name, arity, signature)
        | FSharpMember.Property info ->
            Choice2Of3(info.Name, parametersSignature aliases info.Parameters |> List.map fst)
        | FSharpMember.StaticMember info ->
            let arity, signature = signatureKey aliases info.TypeParameters info.Parameters
            Choice3Of3(info.Name, arity, signature)
    )
    |> List.collect (fun (_, group) ->
        // `defineConfig<'T>(config: Config<'T>)` takes the calls of `defineConfig(config: Config)`
        let rec appliedTypeParameters (typ: FSharpType) =
            match typ with
            | FSharpType.TypeReference reference ->
                reference.TypeArguments
                |> List.collect (fun typeArgument ->
                    match typeArgument with
                    | FSharpType.TypeParameter name -> [ name ]
                    | typeArgument -> appliedTypeParameters typeArgument
                )
            | typ -> FSharpType.children typ |> List.collect appliedTypeParameters

        let rank (parameters: FSharpParameter list) =
            parameters |> List.filter _.IsOptional |> List.length,
            parameters
            |> List.collect (fun parameter -> appliedTypeParameters parameter.Type)
            |> List.distinct
            |> List.length

        let xmlDoc =
            function
            | FSharpMember.Method info
            | FSharpMember.Property info -> info.XmlDoc
            | FSharpMember.StaticMember info -> info.XmlDoc

        let documentation = group |> List.map xmlDoc |> List.tryFind (List.isEmpty >> not)

        let kept =
            group
            |> List.maxBy (
                function
                | FSharpMember.Method info
                | FSharpMember.Property info -> rank info.Parameters
                | FSharpMember.StaticMember info -> rank info.Parameters
            )

        let documented (fsharpMember: FSharpMember) =
            match fsharpMember, documentation with
            | FSharpMember.Method info, Some documentation when info.XmlDoc.IsEmpty ->
                FSharpMember.Method { info with XmlDoc = documentation }
            | FSharpMember.Property info, Some documentation when info.XmlDoc.IsEmpty ->
                FSharpMember.Property { info with XmlDoc = documentation }
            | FSharpMember.StaticMember info, Some documentation when info.XmlDoc.IsEmpty ->
                FSharpMember.StaticMember { info with XmlDoc = documentation }
            | fsharpMember, _ -> fsharpMember

        withReturnTypeOverloads kept group |> List.map documented
    )
    |> withoutShadowedReturnTypeOverloads

let private mergeTypes (aliases: Aliases) (path: string list) (types: FSharpType list) =
    let indexes = Dictionary<string, int>()
    let seenAliases = HashSet<string>()
    let result = ResizeArray<FSharpType>()

    for typ in types do
        match typ with
        // A merged interface and class with a default type parameter both generate the arity alias
        | FSharpType.TypeAlias aliasInfo ->
            if seenAliases.Add($"{aliasInfo.Name}/{aliasInfo.TypeParameters.Length}") then
                result.Add(typ)

        | FSharpType.Interface interfaceInfo ->
            if indexes.ContainsKey(interfaceInfo.Name) then
                let index = indexes.[interfaceInfo.Name]
                let existing = result.[index]

                match existing with
                | FSharpType.Interface existingInterfaceInfo ->
                    let merged =
                        { existingInterfaceInfo with
                            Members =
                                existingInterfaceInfo.Members @ interfaceInfo.Members
                                |> distinctBySignature aliases
                            // `declare global { interface Howl extends _Howl {} }` with `_Howl` the exported `Howl`
                            Inheritance =
                                existingInterfaceInfo.Inheritance @ interfaceInfo.Inheritance
                                |> List.distinct
                                |> List.filter (
                                    function
                                    | FSharpType.TypeReference reference ->
                                        reference.Name <> interfaceInfo.Name
                                        || reference.ModulePath <> path
                                        || reference.TypeArguments.Length
                                           <> interfaceInfo.TypeParameters.Length
                                    | _ -> true
                                )
                            // `interface SeriesModel {}` merged with `class SeriesModel<Opt>`
                            TypeParameters =
                                if
                                    interfaceInfo.TypeParameters.Length >
                                        existingInterfaceInfo.TypeParameters.Length
                                then
                                    interfaceInfo.TypeParameters
                                else
                                    existingInterfaceInfo.TypeParameters
                        }

                    result.[index] <- FSharpType.Interface merged
                | _ -> failwith "Invalid state"
            else
                indexes.Add(interfaceInfo.Name, result.Count)
                result.Add(typ)

        // The overloads of a function expose the same sealed type parameter
        | FSharpType.Union _
        | FSharpType.Delegate _ ->
            if not (result.Contains typ) then
                result.Add(typ)

        // The interface re-exported as a class is the same class
        | FSharpType.Class classInfo ->
            if seenAliases.Add($"class/{classInfo.Name}") then
                result.Add(typ)

        | _ -> result.Add(typ)

    result |> List.ofSeq

let rec private mergeModules (aliases: Aliases) (path: string list) (types: FSharpType list) =
    let indexes = Dictionary<string, int>()
    let result = ResizeArray<FSharpType>()

    for typ in types do
        match typ with
        | FSharpType.Module moduleInfo ->
            let path = path @ [ moduleInfo.Name ]

            let newModuleInfo =
                { moduleInfo with
                    Types = moduleInfo.Types |> mergeTypes aliases path |> mergeModules aliases path
                }

            if indexes.ContainsKey(moduleInfo.Name) then
                let index = indexes.[moduleInfo.Name]
                let existing = result.[index]

                match existing with
                | FSharpType.Module existingModuleInfo ->
                    let merged =
                        { existingModuleInfo with
                            Types =
                                existingModuleInfo.Types @ newModuleInfo.Types
                                |> mergeTypes aliases path
                                |> mergeModules aliases path
                        }

                    result.[index] <- FSharpType.Module merged
                | _ -> failwith "Invalid state"
            else
                indexes.Add(newModuleInfo.Name, result.Count)
                result.Add(newModuleInfo |> FSharpType.Module)

        | _ -> result.Add(typ)

    result |> List.ofSeq

let rec private dropEmptyModules (types: FSharpType list) =
    types
    |> List.choose (fun typ ->
        match typ with
        | FSharpType.Module moduleInfo ->
            match dropEmptyModules moduleInfo.Types with
            | [] -> None
            | moduleTypes -> Some(FSharpType.Module { moduleInfo with Types = moduleTypes })
        | FSharpType.Discard -> None
        | _ -> Some typ
    )

let rec private distinctMembers (aliases: Aliases) (types: FSharpType list) =
    types
    |> List.map (fun typ ->
        match typ with
        | FSharpType.Interface interfaceInfo ->
            FSharpType.Interface
                { interfaceInfo with
                    Members = distinctBySignature aliases interfaceInfo.Members
                }
        // The constructors made of the cases of a union can be the same through a type alias
        | FSharpType.Class classInfo ->
            FSharpType.Class
                { classInfo with
                    SecondaryConstructors =
                        classInfo.SecondaryConstructors
                        |> List.distinctBy (fun constructorInfo ->
                            parametersSignature aliases constructorInfo.Parameters
                        )
                }
        | FSharpType.Module moduleInfo ->
            FSharpType.Module
                { moduleInfo with
                    Types = distinctMembers aliases moduleInfo.Types
                }
        | _ -> typ
    )

/// TypeScript resolves a call to the first declaration it matches
let rec disambiguateOverloads (aliases: Aliases) (types: FSharpType list) : FSharpType list =
    let requiredKey (fsharpMember: FSharpMember) =
        let key
            (name: string)
            (isStatic: bool)
            (typeParameters: FSharpTypeParameter list)
            (parameters: FSharpParameter list)
            (attributes: FSharpAttribute list)
            (returnType: FSharpType)
            =
            if parameters.IsEmpty then
                None
            else
                Some(
                    name,
                    isStatic,
                    typeParameters,
                    parameters
                    |> List.filter (fun parameter -> not parameter.IsOptional)
                    |> parametersSignature aliases,
                    if List.contains FSharpAttribute.AllowOverloadOnReturnType attributes then
                        Some returnType
                    else
                        None
                )

        match fsharpMember with
        | FSharpMember.Method info ->
            key
                info.Name
                info.IsStatic
                info.TypeParameters
                info.Parameters
                info.Attributes
                info.Type
        | FSharpMember.StaticMember info ->
            key info.Name true info.TypeParameters info.Parameters info.Attributes info.Type
        | FSharpMember.Property _ -> None

    let promoteLeadingOptional (fsharpMember: FSharpMember) =
        let promote (parameters: FSharpParameter list) =
            match parameters |> List.tryFindIndex _.IsOptional with
            | None -> None
            | Some index ->
                parameters
                |> List.mapi (fun currentIndex parameter ->
                    if currentIndex = index then
                        { parameter with IsOptional = false }
                    else
                        parameter
                )
                |> Some

        match fsharpMember with
        | FSharpMember.Method info ->
            promote info.Parameters
            |> Option.map (fun parameters ->
                FSharpMember.Method { info with Parameters = parameters }
            )
        | FSharpMember.StaticMember info ->
            promote info.Parameters
            |> Option.map (fun parameters ->
                FSharpMember.StaticMember { info with Parameters = parameters }
            )
        | FSharpMember.Property _ -> Some fsharpMember

    let disambiguate (members: FSharpMember list) =
        let taken =
            HashSet<
                string *
                bool *
                FSharpTypeParameter list *
                (FSharpType * bool) list *
                FSharpType option
             >()

        members
        |> List.choose (fun fsharpMember ->
            match requiredKey fsharpMember with
            | None -> Some fsharpMember
            | Some key ->
                let rec free (candidate: FSharpMember) (key: _) =
                    if not (taken.Contains key) then
                        taken.Add key |> ignore
                        Some candidate
                    else
                        match promoteLeadingOptional candidate with
                        | None -> None
                        | Some promoted ->
                            match requiredKey promoted with
                            | None -> None
                            | Some promotedKey -> free promoted promotedKey

                free fsharpMember key
        )

    types
    |> List.map (
        function
        | FSharpType.Interface interfaceInfo ->
            FSharpType.Interface
                { interfaceInfo with
                    Members = disambiguate interfaceInfo.Members
                }
        | FSharpType.Module moduleInfo ->
            FSharpType.Module
                { moduleInfo with
                    Types = disambiguateOverloads aliases moduleInfo.Types
                }
        | typ -> typ
    )

/// <summary>
/// If a type is declared twice, merge them into one.
///
/// This can happens because TypeScript allows multiple declarations of the same type.
///
/// Example:
///
/// <code lang="typescript">
/// interface A {
///    a: string;
/// }
///
/// interface A {
///   b: number;
/// }
/// </code>
/// </summary>
/// <param name="fsharpTypes"></param>
/// <returns>
/// A new list of types with the duplicates merged.
/// </returns>
// F# compares function types without their parameter names
let rec private withoutParameterNames (typ: FSharpType) : FSharpType =
    match typ with
    | FSharpType.Function functionType ->
        { functionType with
            Parameters =
                functionType.Parameters
                |> List.map (fun parameter ->
                    { parameter with
                        Name = ""
                        Type = withoutParameterNames parameter.Type
                    }
                )
            ReturnType = withoutParameterNames functionType.ReturnType
        }
        |> FSharpType.Function
    | typ -> FSharpType.mapChildren withoutParameterNames typ

// `PowerEasing` and `BackEasing` abbreviating the same function type would be one `op_Implicit` twice (FS0438)
let rec private unionConversions (aliases: Aliases) (types: FSharpType list) =
    types
    |> List.map (fun typ ->
        match typ with
        | FSharpType.Union unionInfo ->
            let caseTypes =
                match
                    unionInfo.Cases
                    |> List.choose (
                        function
                        | FSharpUnionCase.Field(_, caseType) -> Some caseType
                        | _ -> None
                    )
                with
                | [] -> unionInfo.Conversions
                | fieldTypes -> fieldTypes

            FSharpType.Union
                { unionInfo with
                    Conversions =
                        caseTypes
                        |> List.distinctBy (signatureType aliases >> withoutParameterNames)
                }
        | FSharpType.Module moduleInfo ->
            FSharpType.Module
                { moduleInfo with
                    Types = unionConversions aliases moduleInfo.Types
                }
        | _ -> typ
    )

let applyWith (aliases: Aliases) (types: FSharpType list) =
    types
    |> mergeTypes aliases []
    |> mergeModules aliases []
    |> dropEmptyModules
    |> distinctMembers aliases
    |> unionConversions aliases

let apply (types: FSharpType list) = applyWith (aliasesOf types) types
