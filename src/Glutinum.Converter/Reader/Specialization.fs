module Glutinum.Converter.Reader.Specialization

open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types
open TypeScript
open Fable.Core.JsInterop
open Glutinum.Converter.Reader.Utils
open Glutinum.Converter.Reader.MemberTypes

let private maxDepth = 2

let private referencedName (node: Ts.TypeNode) =
    let node = removeParenthesizedType node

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

let private referencedSymbol (checker: Ts.TypeChecker) (node: Ts.TypeNode) =
    let node = removeParenthesizedType node

    if node.kind = Ts.SyntaxKind.TypeReference then
        symbolAtLocation checker !!(node :?> Ts.TypeReferenceNode).typeName
        |> Option.bind (resolveAlias checker)
    else
        None

let private isInterfaceOrClassDeclaration (declaration: Ts.Declaration) =
    declaration.kind = Ts.SyntaxKind.InterfaceDeclaration
    || declaration.kind = Ts.SyntaxKind.ClassDeclaration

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
        | Ts.SyntaxKind.ParenthesizedType -> walk visited names (removeParenthesizedType node)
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

                let fromAlias () =
                    let aliasDeclaration =
                        referencedSymbol checker node
                        |> Option.bind (fun symbol -> symbol.declarations)
                        |> Option.bind (
                            Seq.tryFind (fun declaration ->
                                declaration.kind = Ts.SyntaxKind.TypeAliasDeclaration
                            )
                        )
                        |> Option.map (fun declaration -> declaration :?> Ts.TypeAliasDeclaration)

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

                        if aliasNames.IsEmpty then
                            []
                        else
                            let names = String.concat "," aliasNames

                            let key =
                                $"{aliasDeclaration.pos}:{aliasDeclaration.getSourceFile().fileName}:{names}"

                            if visited.Contains key then
                                []
                            else
                                walk (visited.Add key) aliasNames aliasDeclaration.``type``
                    | None -> []

                if typeArguments |> List.exists isTested then
                    fromArguments @ fromAlias ()
                else
                    fromArguments
        | _ -> []

    let isSpecific (node: Ts.TypeNode) =
        node.kind = Ts.SyntaxKind.TypeReference
        && (node :?> Ts.TypeReferenceNode).typeArguments.IsNone
        && (referencedSymbol checker node
            |> Option.bind (fun symbol -> symbol.declarations)
            |> Option.bind Seq.tryHead
            |> Option.exists (fun declaration ->
                isInterfaceOrClassDeclaration declaration
                && not (isLibraryFile (declaration.getSourceFile().fileName))
            ))

    walk Set.empty (Set.singleton typeParameterName) returnType
    |> List.map removeParenthesizedType
    |> List.filter isSpecific
    |> List.map (fun node -> node, checker.getTypeFromTypeNode node)
    |> List.distinctBy snd
    // A branch tested after one of a base type is never taken
    |> List.fold
        (fun (kept: (Ts.TypeNode * Ts.Type) list) (node, typ) ->
            if
                kept
                |> List.exists (fun (_, earlier) -> checker.isTypeAssignableTo (typ, earlier))
            then
                kept
            else
                (node, typ) :: kept
        )
        []
    |> List.rev
    |> List.map fst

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
    && (typ.symbol.declarations
        |> Option.bind Seq.tryHead
        |> Option.exists isInterfaceOrClassDeclaration)

type private Walk =
    {
        Root: string
        Visiting: Set<string>
        Depth: int
    }

let private instantiationKey (checker: Ts.TypeChecker) (walk: Walk) (typ: Ts.Type) =
    $"{walk.Root}|{checker.typeToString typ}"

let private readTypeAt (reader: ITypeScriptReader) (contextNode: Ts.Node) (typ: Ts.Type) =
    reader.checker.typeToTypeNode (
        typ,
        enclosingDeclarationOf contextNode,
        Some typeNodeBuilderFlags
    )
    |> Option.map (fun typeNode ->
        let previousContext = reader.SyntheticContext
        reader.SyntheticContext <- Some contextNode

        try
            reader.ReadTypeNode typeNode
        finally
            reader.SyntheticContext <- previousContext
    )

let rec private readResolved
    (reader: ITypeScriptReader)
    (contextNode: Ts.Node)
    (selfAlias: Ts.Symbol)
    (walk: Walk)
    (name: string option)
    (typ: Ts.Type)
    : GlueType
    =
    match typ.flags with
    | HasTypeFlags Ts.TypeFlags.Intersection ->
        readObject reader contextNode selfAlias walk name typ
    | HasTypeFlags Ts.TypeFlags.Object when not (isInterfaceOrClass typ) ->
        readObject reader contextNode selfAlias walk name typ
    | _ ->
        readTypeAt reader contextNode typ
        |> Option.defaultValue (GlueType.Primitive GluePrimitive.Any)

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
        if isInterfaceOrClass part then
            readTypeAt reader contextNode part
            |> Option.filter (
                function
                | GlueType.TypeReference _ -> true
                | _ -> false
            )
        else
            None

    let readParts =
        parts
        |> List.filter (not << isEmpty)
        |> List.map (fun part -> part, readReference part)

    let references = readParts |> List.choose snd

    let flattened = readParts |> List.filter (snd >> Option.isNone) |> List.map fst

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

            match read with
            | Some(GlueMember.Property info) when isSelf selfAlias propertyType ->
                let propertyId = instantiationKey checker walk propertyType

                if walk.Visiting.Contains propertyId then
                    let cycle: GlueSpecialization =
                        {
                            Id = propertyId
                            Name = None
                            References = []
                            Members = []
                        }

                    GlueMember.Property
                        { info with
                            Type = GlueType.Specialization cycle
                        }
                    |> Some
                elif walk.Depth + 1 < maxDepth then
                    let specialized =
                        readResolved
                            reader
                            contextNode
                            selfAlias
                            { walk with Depth = walk.Depth + 1 }
                            None
                            propertyType

                    GlueMember.Property { info with Type = specialized } |> Some
                else
                    read
            | read -> read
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

type private Plan =
    {
        Parts: SignatureParts
        TypeParameter: Ts.TypeParameterDeclaration
        Name: string
        Tested: Ts.TypeNode list
        ReturnAlias: Ts.Symbol
    }

let private planOf (checker: Ts.TypeChecker) (declaration: Ts.Declaration) : Plan option =
    signatureParts declaration
    |> Option.bind (fun parts ->
        referencedSymbol checker parts.ReturnType
        |> Option.bind (fun returnAlias ->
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

                if isParameterType then
                    match testedTypes checker name parts.ReturnType with
                    | [] -> None
                    | tested ->
                        Some
                            {
                                Parts = parts
                                TypeParameter = typeParameter
                                Name = name
                                Tested = tested
                                ReturnAlias = returnAlias
                            }
                else
                    None
            )
        )
    )

let private overloadsOf
    (reader: ITypeScriptReader)
    (declaration: Ts.Declaration)
    (plan: Plan)
    (typeParameters: GlueTypeParameter list)
    (parameters: GlueParameter list)
    : (GlueTypeParameter list * GlueParameter list * GlueType) list
    =
    let checker = reader.checker
    let defaults = enclosingDefaults declaration

    let returnTypeFor (argument: Ts.TypeNode) =
        let substituted =
            Deferred.substituteBoundTypeParameters
                (defaults.Add(plan.Name, argument))
                plan.Parts.ReturnType

        let argumentType = checker.getTypeFromTypeNode argument

        let argumentName =
            if isNull (box argumentType.symbol) then
                checker.typeToString argumentType
            else
                argumentType.symbol.name
            |> Naming.sanitizeTypeName

        let walk =
            {
                Root = $"{declaration.getSourceFile().fileName}:{declaration.pos}:{argumentName}"
                Visiting = Set.empty
                Depth = 0
            }

        checker.getTypeFromTypeNode substituted
        |> readResolved
            reader
            declaration
            plan.ReturnAlias
            walk
            (Some $"{plan.ReturnAlias.name}Of{String.capitalizeFirstLetter argumentName}")

    let otherTypeParameters =
        typeParameters
        |> List.filter (fun glueTypeParameter -> glueTypeParameter.Name <> plan.Name)

    let overloads =
        plan.Tested
        |> List.map (fun testedType ->
            let argument = reader.ReadTypeNode testedType

            let parameters =
                parameters
                |> List.map (
                    GlueSubstitution.substituteParameter (Map.ofList [ plan.Name, argument ])
                )

            otherTypeParameters, parameters, returnTypeFor testedType
        )

    let fallbackArgument =
        plan.TypeParameter.``constraint``
        |> Option.defaultWith (fun () ->
            ts.factory.createKeywordTypeNode Ts.SyntaxKind.UnknownKeyword :> Ts.TypeNode
            |> adopt plan.Parts.ReturnType
        )

    overloads @ [ typeParameters, parameters, returnTypeFor fallbackArgument ]

let trySpecialize
    (reader: ITypeScriptReader)
    (declaration: Ts.Declaration)
    : GlueMember list option
    =
    planOf reader.checker declaration
    |> Option.map (fun plan ->
        let declared = reader.ReadDeclaration declaration
        let typeParameters, parameters = declaredSignature declared

        overloadsOf reader declaration plan typeParameters parameters
        |> List.map (fun (typeParameters, parameters, returnType) ->
            withSignature typeParameters parameters returnType declared
        )
    )

let readMember (reader: ITypeScriptReader) (declaration: Ts.Declaration) : GlueMember list =
    trySpecialize reader declaration
    |> Option.defaultWith (fun () -> [ reader.ReadDeclaration declaration ])

let readStatement (reader: ITypeScriptReader) (statement: Ts.Node) : GlueType list =
    let declaration = statement :?> Ts.Declaration

    match planOf reader.checker declaration with
    | None -> [ reader.ReadNode statement ]
    | Some plan ->
        let specialize (info: GlueFunctionDeclaration) wrap =
            overloadsOf reader declaration plan info.TypeParameters info.Parameters
            |> List.map (fun (typeParameters, parameters, returnType) ->
                wrap
                    { info with
                        TypeParameters = typeParameters
                        Parameters = parameters
                        Type = returnType
                    }
            )

        match reader.ReadNode statement with
        | GlueType.FunctionDeclaration info -> specialize info GlueType.FunctionDeclaration
        | GlueType.ExportDefault(GlueType.FunctionDeclaration info) ->
            specialize info (GlueType.FunctionDeclaration >> GlueType.ExportDefault)
        | declared -> [ declared ]
