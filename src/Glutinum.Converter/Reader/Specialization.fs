module Glutinum.Converter.Reader.Specialization

open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types
open TypeScript
open Fable.Core.JsInterop
open Glutinum.Converter.Reader.Utils
open Glutinum.Converter.Reader.MemberTypes

let private maxDepth = 2

let rec private unparenthesized (node: Ts.TypeNode) =
    if node.kind = Ts.SyntaxKind.ParenthesizedType then
        unparenthesized (node :?> Ts.ParenthesizedTypeNode).``type``
    else
        node

let private referencedName (node: Ts.TypeNode) =
    let node = unparenthesized node

    if node.kind = Ts.SyntaxKind.TypeReference then
        let typeReferenceNode = node :?> Ts.TypeReferenceNode
        let typeName: Ts.Node = !!typeReferenceNode.typeName

        if
            typeReferenceNode.typeArguments.IsNone
            && typeName.kind = Ts.SyntaxKind.Identifier
        then
            Some(identifierText typeName)
        else
            None
    else
        None

let private isLibraryFile (fileName: string) =
    let fileName = String.normalizePath fileName
    let baseName = fileName.Substring(fileName.LastIndexOf '/' + 1)
    baseName.StartsWith "lib." && baseName.EndsWith ".d.ts"

let private testedTypes
    (checker: Ts.TypeChecker)
    (typeParameterName: string)
    (returnType: Ts.TypeNode)
    : Ts.TypeNode list
    =
    let rec walk
        (visited: Set<string>)
        (names: Set<string>)
        (node: Ts.TypeNode)
        : Ts.TypeNode list
        =
        let isTested (node: Ts.TypeNode) =
            referencedName node |> Option.exists names.Contains

        let walkAll (nodes: Ts.TypeNode seq) =
            nodes |> Seq.toList |> List.collect (walk visited names)

        match node.kind with
        | Ts.SyntaxKind.ParenthesizedType -> walk visited names (unparenthesized node)
        | Ts.SyntaxKind.UnionType -> walkAll (node :?> Ts.UnionTypeNode).types
        | Ts.SyntaxKind.IntersectionType -> walkAll (node :?> Ts.IntersectionTypeNode).types
        | Ts.SyntaxKind.ConditionalType ->
            let conditionalTypeNode = node :?> Ts.ConditionalTypeNode

            let tested =
                if isTested conditionalTypeNode.checkType then
                    [ conditionalTypeNode.extendsType ]
                else
                    []

            tested
            @ walk visited names conditionalTypeNode.trueType
            @ walk visited names conditionalTypeNode.falseType
        | Ts.SyntaxKind.TypeReference ->
            let typeReferenceNode = node :?> Ts.TypeReferenceNode

            match typeReferenceNode.typeArguments with
            | None -> []
            | Some typeArguments ->
                let typeArguments = Seq.toList typeArguments

                let fromArguments = typeArguments |> List.collect (walk visited names)

                let aliasDeclaration =
                    symbolAtLocation checker !!typeReferenceNode.typeName
                    |> Option.bind (resolveAlias checker)
                    |> Option.bind (fun symbol -> symbol.declarations)
                    |> Option.bind (
                        Seq.tryFind (fun declaration ->
                            declaration.kind = Ts.SyntaxKind.TypeAliasDeclaration
                        )
                    )
                    |> Option.map (fun declaration -> declaration :?> Ts.TypeAliasDeclaration)

                let fromAlias =
                    match aliasDeclaration with
                    | Some aliasDeclaration ->
                        let aliasNames =
                            match aliasDeclaration.typeParameters with
                            | Some typeParameters ->
                                typeParameters
                                |> Seq.toList
                                |> List.indexed
                                |> List.choose (fun (index, typeParameter) ->
                                    match List.tryItem index typeArguments with
                                    | Some argument when isTested argument ->
                                        Some(identifierText typeParameter.name)
                                    | _ -> None
                                )
                                |> set
                            | None -> Set.empty

                        let key =
                            $"{aliasDeclaration.pos}:{aliasDeclaration.getSourceFile().fileName}:%A{Set.toList aliasNames}"

                        if aliasNames.IsEmpty || visited.Contains key then
                            []
                        else
                            walk (visited.Add key) aliasNames aliasDeclaration.``type``
                    | None -> []

                fromArguments @ fromAlias
        | _ -> []

    let isSpecific (node: Ts.TypeNode) =
        let node = unparenthesized node

        node.kind = Ts.SyntaxKind.TypeReference
        && (node :?> Ts.TypeReferenceNode).typeArguments.IsNone
        && (symbolAtLocation checker !!(node :?> Ts.TypeReferenceNode).typeName
            |> Option.bind (resolveAlias checker)
            |> Option.bind (fun symbol -> symbol.declarations)
            |> Option.bind Seq.tryHead
            |> Option.exists (fun declaration ->
                (declaration.kind = Ts.SyntaxKind.InterfaceDeclaration
                 || declaration.kind = Ts.SyntaxKind.ClassDeclaration)
                && not (isLibraryFile (declaration.getSourceFile().fileName))
            ))

    walk Set.empty (Set.singleton typeParameterName) returnType
    |> List.map unparenthesized
    |> List.filter isSpecific
    |> List.distinctBy (fun node -> checker.getTypeFromTypeNode node)
    // A branch tested after one of a base type is never taken
    |> List.fold
        (fun (kept: Ts.TypeNode list) node ->
            let typ = checker.getTypeFromTypeNode node

            if
                kept
                |> List.exists (fun earlier ->
                    checker.isTypeAssignableTo (typ, checker.getTypeFromTypeNode earlier)
                )
            then
                kept
            else
                kept @ [ node ]
        )
        []

let private enclosingDefaults (signature: Ts.Node) : Map<string, Ts.TypeNode> =
    let rec collect (node: Ts.Node) (bound: Map<string, Ts.TypeNode>) =
        if isNull node then
            bound
        else
            let bound =
                match node.kind with
                | Ts.SyntaxKind.TypeAliasDeclaration
                | Ts.SyntaxKind.InterfaceDeclaration
                | Ts.SyntaxKind.ClassDeclaration ->
                    let typeParameters: Ts.NodeArray<Ts.TypeParameterDeclaration> option =
                        node?typeParameters

                    (bound, typeParameters |> Option.map Seq.toList |> Option.defaultValue [])
                    ||> List.fold (fun bound typeParameter ->
                        let name = identifierText typeParameter.name

                        match typeParameter.``default`` with
                        | Some default_ when not (bound.ContainsKey name) ->
                            bound.Add(name, default_)
                        | _ -> bound
                    )
                | _ -> bound

            collect node.parent bound

    collect signature.parent Map.empty

let private isSelf (selfAlias: Ts.Symbol) (typ: Ts.Type) =
    match typ.aliasSymbol with
    | Some aliasSymbol -> obj.ReferenceEquals(aliasSymbol, selfAlias)
    | None -> false

let private isInterfaceOrClass (typ: Ts.Type) =
    typ.aliasSymbol.IsNone
    && not (isNull (box typ.symbol))
    && (
        match typ.symbol.declarations with
        | Some declarations when declarations.Count > 0 ->
            declarations.[0].kind = Ts.SyntaxKind.InterfaceDeclaration
            || declarations.[0].kind = Ts.SyntaxKind.ClassDeclaration
        | _ -> false
    )

type private Walk =
    {
        Root: string
        Visiting: Set<string>
        Depth: int
    }

let private instantiationKey (checker: Ts.TypeChecker) (walk: Walk) (typ: Ts.Type) =
    $"{walk.Root}|{checker.typeToString typ}"

let rec private readResolved
    (reader: ITypeScriptReader)
    (contextNode: Ts.Node)
    (selfAlias: Ts.Symbol)
    (walk: Walk)
    (name: string option)
    (typ: Ts.Type)
    : GlueType
    =
    let checker = reader.checker

    let readAsIs () =
        match
            checker.typeToTypeNode (
                typ,
                enclosingDeclarationOf contextNode,
                Some typeNodeBuilderFlags
            )
        with
        | Some typeNode ->
            let previousContext = reader.SyntheticContext
            reader.SyntheticContext <- Some contextNode

            try
                reader.ReadTypeNode typeNode
            finally
                reader.SyntheticContext <- previousContext
        | None -> GlueType.Primitive GluePrimitive.Any

    match typ.flags with
    | HasTypeFlags Ts.TypeFlags.Intersection ->
        readObject reader contextNode selfAlias walk name typ
    | HasTypeFlags Ts.TypeFlags.Object when not (isInterfaceOrClass typ) ->
        readObject reader contextNode selfAlias walk name typ
    | _ -> readAsIs ()

and private readObject
    (reader: ITypeScriptReader)
    (contextNode: Ts.Node)
    (selfAlias: Ts.Symbol)
    (walk: Walk)
    (name: string option)
    (typ: Ts.Type)
    : GlueType
    =
    let checker = reader.checker
    let id = instantiationKey checker walk typ

    let walk =
        { walk with
            Visiting = walk.Visiting.Add id
        }

    let parts =
        match typ.flags with
        | HasTypeFlags Ts.TypeFlags.Intersection ->
            (typ :?> Ts.UnionOrIntersectionType).types |> Seq.toList
        | _ -> [ typ ]

    let isEmpty (part: Ts.Type) =
        (checker.getPropertiesOfType part).Count = 0
        && (checker.getSignaturesOfType (part, Ts.SignatureKind.Call)).Count = 0

    let readReference (part: Ts.Type) =
        match
            checker.typeToTypeNode (
                part,
                enclosingDeclarationOf contextNode,
                Some typeNodeBuilderFlags
            )
        with
        | Some typeNode ->
            let previousContext = reader.SyntheticContext
            reader.SyntheticContext <- Some contextNode

            try
                match reader.ReadTypeNode typeNode with
                | GlueType.TypeReference _ as reference -> Some reference
                | _ -> None
            finally
                reader.SyntheticContext <- previousContext
        | None -> None

    let readParts =
        parts
        |> List.filter (not << isEmpty)
        |> List.map (fun part ->
            if isInterfaceOrClass part then
                part, readReference part
            else
                part, None
        )

    let references = readParts |> List.choose snd

    let flattened =
        readParts
        |> List.choose (fun (part, reference) ->
            match reference with
            | Some _ -> None
            | None -> Some part
        )

    let members =
        flattened
        |> List.collect (checker.getPropertiesOfType >> Seq.toList)
        |> List.distinctBy _.name
        |> List.choose (fun property ->
            let read =
                match property.declarations with
                | Some declarations when declarations.Count = 1 ->
                    Some(readInstantiatedMember reader contextNode property declarations.[0])
                | _ -> readPropertyWithoutDeclaration reader contextNode property

            let propertyType = checker.getTypeOfSymbol property

            let specialized =
                if isSelf selfAlias propertyType then
                    let propertyId = instantiationKey checker walk propertyType

                    if walk.Visiting.Contains propertyId then
                        ({
                            Id = propertyId
                            Name = None
                            References = []
                            Members = []
                        }
                        : GlueSpecialization)
                        |> GlueType.Specialization
                        |> Some
                    elif walk.Depth + 1 < maxDepth then
                        readResolved
                            reader
                            contextNode
                            selfAlias
                            { walk with Depth = walk.Depth + 1 }
                            None
                            propertyType
                        |> Some
                    else
                        None
                else
                    None

            match read, specialized with
            | Some(GlueMember.Property info), Some specialized ->
                GlueMember.Property { info with Type = specialized } |> Some
            | read, _ -> read
        )

    match references, members with
    | [ single ], [] -> single
    | _ ->
        ({
            Id = id
            Name = name
            References = references
            Members = members
        }
        : GlueSpecialization)
        |> GlueType.Specialization

let private adopt (like: Ts.Node) (synthesized: Ts.TypeNode) : Ts.TypeNode =
    emitJsExpr
        (synthesized, like, int Ts.NodeFlags.Synthesized)
        """(function (node, like, flag) {
            return Object.assign(node, { flags: node.flags & ~flag, pos: like.pos, end: like.end, parent: like.parent });
        })($0, $1, $2)"""

type private SignatureParts =
    {
        TypeParameters: Ts.TypeParameterDeclaration list
        Parameters: Ts.ParameterDeclaration list
        ReturnType: Ts.TypeNode
    }

let private signatureParts (declaration: Ts.Declaration) =
    match declaration.kind with
    | Ts.SyntaxKind.CallSignature
    | Ts.SyntaxKind.MethodSignature
    | Ts.SyntaxKind.MethodDeclaration
    | Ts.SyntaxKind.FunctionDeclaration ->
        let typeParameters: Ts.NodeArray<Ts.TypeParameterDeclaration> option =
            declaration?typeParameters

        let returnType: Ts.TypeNode option = declaration?``type``

        match typeParameters, returnType with
        | Some typeParameters, Some returnType ->
            {
                TypeParameters = Seq.toList typeParameters
                Parameters =
                    Seq.toList (declaration?parameters: Ts.NodeArray<Ts.ParameterDeclaration>)
                ReturnType = returnType
            }
            |> Some
        | _ -> None
    | _ -> None

let private withSignature
    (typeParameters: GlueTypeParameter list)
    (parameters: GlueParameter list)
    (returnType: GlueType)
    (glueMember: GlueMember)
    =
    match glueMember with
    | GlueMember.CallSignature info ->
        GlueMember.CallSignature
            { info with
                TypeParameters = typeParameters
                Parameters = parameters
                Type = returnType
            }
    | GlueMember.MethodSignature info ->
        GlueMember.MethodSignature
            { info with
                TypeParameters = typeParameters
                Parameters = parameters
                Type = returnType
            }
    | GlueMember.Method info ->
        GlueMember.Method
            { info with
                TypeParameters = typeParameters
                Parameters = parameters
                Type = returnType
            }
    | glueMember -> glueMember

let private declaredSignature (glueMember: GlueMember) =
    match glueMember with
    | GlueMember.CallSignature info -> info.TypeParameters, info.Parameters
    | GlueMember.MethodSignature info -> info.TypeParameters, info.Parameters
    | GlueMember.Method info -> info.TypeParameters, info.Parameters
    | _ -> [], []

let private overloadsOf
    (reader: ITypeScriptReader)
    (declaration: Ts.Declaration)
    (typeParameters: GlueTypeParameter list)
    (parameters: GlueParameter list)
    : (GlueTypeParameter list * GlueParameter list * GlueType) list option
    =
    let checker = reader.checker

    signatureParts declaration
    |> Option.bind (fun parts ->
        let returnAlias =
            match (unparenthesized parts.ReturnType).kind with
            | Ts.SyntaxKind.TypeReference ->
                symbolAtLocation
                    checker
                    !!(unparenthesized parts.ReturnType :?> Ts.TypeReferenceNode).typeName
                |> Option.bind (resolveAlias checker)
            | _ -> None

        parts.TypeParameters
        |> List.tryPick (fun typeParameter ->
            let name = identifierText typeParameter.name

            let isParameterType =
                parts.Parameters
                |> List.exists (fun parameter ->
                    parameter.questionToken.IsNone
                    && parameter.dotDotDotToken.IsNone
                    && parameter.``type`` |> Option.bind referencedName = Some name
                )

            if not isParameterType then
                None
            else
                match testedTypes checker name parts.ReturnType, returnAlias with
                | [], _
                | _, None -> None
                | tested, Some returnAlias -> Some(typeParameter, name, tested, returnAlias)
        )
        |> Option.map (fun (typeParameter, name, tested, returnAlias) ->
            let defaults = enclosingDefaults declaration

            let otherTypeParameters =
                typeParameters
                |> List.filter (fun glueTypeParameter -> glueTypeParameter.Name <> name)

            let returnTypeFor (argument: Ts.TypeNode) =
                let bindings = defaults.Add(name, argument)

                let substituted = Deferred.substituteBoundTypeParameters bindings parts.ReturnType

                let argumentType = checker.getTypeFromTypeNode argument

                let argumentName =
                    if isNull (box argumentType.symbol) then
                        checker.typeToString argumentType
                    else
                        argumentType.symbol.name
                    |> Naming.sanitizeTypeName

                let walk =
                    {
                        Root =
                            $"{declaration.getSourceFile().fileName}:{declaration.pos}:{argumentName}"
                        Visiting = Set.empty
                        Depth = 0
                    }

                checker.getTypeFromTypeNode substituted
                |> readResolved
                    reader
                    declaration
                    returnAlias
                    walk
                    (Some $"{returnAlias.name}Of{String.capitalizeFirstLetter argumentName}")

            let overloads =
                tested
                |> List.map (fun testedType ->
                    let argument = reader.ReadTypeNode testedType

                    let parameters =
                        parameters
                        |> List.map (
                            GlueSubstitution.substituteParameter (Map.ofList [ name, argument ])
                        )

                    otherTypeParameters, parameters, returnTypeFor testedType
                )

            let fallbackArgument =
                typeParameter.``constraint``
                |> Option.defaultWith (fun () ->
                    ts.factory.createKeywordTypeNode Ts.SyntaxKind.UnknownKeyword :> Ts.TypeNode
                    |> adopt parts.ReturnType
                )

            overloads @ [ typeParameters, parameters, returnTypeFor fallbackArgument ]
        )
    )

let readSignature (reader: ITypeScriptReader) (declaration: Ts.Declaration) : GlueMember list =
    let declared = reader.ReadDeclaration declaration
    let typeParameters, parameters = declaredSignature declared

    match overloadsOf reader declaration typeParameters parameters with
    | Some overloads ->
        overloads
        |> List.map (fun (typeParameters, parameters, returnType) ->
            withSignature typeParameters parameters returnType declared
        )
    | None -> [ declared ]

let readFunctionDeclaration
    (reader: ITypeScriptReader)
    (declaration: Ts.FunctionDeclaration)
    : GlueType list
    =
    let declared = reader.ReadNode declaration

    let overloads (info: GlueFunctionDeclaration) =
        overloadsOf reader declaration info.TypeParameters info.Parameters
        |> Option.map (
            List.map (fun (typeParameters, parameters, returnType) ->
                { info with
                    TypeParameters = typeParameters
                    Parameters = parameters
                    Type = returnType
                }
            )
        )

    match declared with
    | GlueType.FunctionDeclaration info ->
        match overloads info with
        | Some overloads -> overloads |> List.map GlueType.FunctionDeclaration
        | None -> [ declared ]
    | GlueType.ExportDefault(GlueType.FunctionDeclaration info) ->
        match overloads info with
        | Some overloads ->
            overloads |> List.map (GlueType.FunctionDeclaration >> GlueType.ExportDefault)
        | None -> [ declared ]
    | _ -> [ declared ]

let readMembers (reader: ITypeScriptReader) (declarations: Ts.Declaration list) : GlueMember list =
    declarations |> List.collect (readSignature reader)

let readStatement (reader: ITypeScriptReader) (statement: Ts.Node) : GlueType list =
    if statement.kind = Ts.SyntaxKind.FunctionDeclaration then
        readFunctionDeclaration reader (statement :?> Ts.FunctionDeclaration)
    else
        [ reader.ReadNode statement ]
