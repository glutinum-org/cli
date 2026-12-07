module Glutinum.Converter.Reader.Specialization

open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types
open TypeScript
open Fable.Core.JsInterop
open Glutinum.Converter.Reader.Utils
open Glutinum.Converter.Reader.MemberTypes

let private maxArgumentNesting = 1

let private maxDepth = 8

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

let private isLanguageLibraryFile (fileName: string) =
    let fileName = String.normalizePath fileName
    let baseName = fileName.Substring(fileName.LastIndexOf '/' + 1)

    (baseName.StartsWith "lib.es" || baseName.StartsWith "lib.decorators")
    && baseName.EndsWith ".d.ts"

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

let private isTested (names: Set<string>) (node: Ts.TypeNode) =
    referencedName node |> Option.exists names.Contains

let private typeAliasDeclarationOf
    (checker: Ts.TypeChecker)
    (node: Ts.TypeNode)
    : Ts.TypeAliasDeclaration option
    =
    referencedSymbol checker node
    |> Option.bind (fun symbol -> symbol.declarations)
    |> Option.bind (
        Seq.tryFind (fun declaration -> declaration.kind = Ts.SyntaxKind.TypeAliasDeclaration)
    )
    |> Option.map (fun declaration -> declaration :?> Ts.TypeAliasDeclaration)

let private aliasParametersBoundToTested
    (names: Set<string>)
    (aliasDeclaration: Ts.TypeAliasDeclaration)
    (typeArguments: Ts.TypeNode list)
    : Set<string>
    =
    match aliasDeclaration.typeParameters with
    | Some typeParameters ->
        typeParameters
        |> Seq.toList
        |> List.indexed
        |> List.choose (fun (index, typeParameter) ->
            match List.tryItem index typeArguments with
            | Some argument when isTested names argument -> Some(identifierText typeParameter.name)
            | _ -> None
        )
        |> set
    | None -> Set.empty

let private isSpecific (checker: Ts.TypeChecker) (node: Ts.TypeNode) =
    node.kind = Ts.SyntaxKind.TypeReference
    && (node :?> Ts.TypeReferenceNode).typeArguments.IsNone
    && (referencedSymbol checker node
        |> Option.bind (fun symbol -> symbol.declarations)
        |> Option.bind Seq.tryHead
        |> Option.exists (fun declaration ->
            isInterfaceOrClassDeclaration declaration
            && not (isLanguageLibraryFile (declaration.getSourceFile().fileName))
        ))

type private TestedWalk =
    {
        Visited: Set<string>
        Names: Set<string>
        TestedBefore: Ts.Type list
    }

let rec private walkTested
    (checker: Ts.TypeChecker)
    (state: TestedWalk)
    (node: Ts.TypeNode)
    : Ts.TypeNode list
    =
    let walk = walkTested checker state

    match node.kind with
    | Ts.SyntaxKind.ParenthesizedType -> walk (removeParenthesizedType node)
    | Ts.SyntaxKind.UnionType ->
        (node :?> Ts.UnionTypeNode).types |> Seq.toList |> List.collect walk
    | Ts.SyntaxKind.IntersectionType ->
        (node :?> Ts.IntersectionTypeNode).types |> Seq.toList |> List.collect walk
    | Ts.SyntaxKind.ConditionalType ->
        let conditionalTypeNode = node :?> Ts.ConditionalTypeNode
        let extendsType = removeParenthesizedType conditionalTypeNode.extendsType

        if
            isTested state.Names conditionalTypeNode.checkType
            && isSpecific checker extendsType
        then
            let testedType = checker.getTypeFromTypeNode extendsType

            // A branch tested after one of a base type is never taken
            let isUnreachable =
                state.TestedBefore
                |> List.exists (fun earlier -> checker.isTypeAssignableTo (testedType, earlier))

            let tested =
                if isUnreachable then
                    []
                else
                    [ extendsType ]

            tested
            @ walk conditionalTypeNode.trueType
            @ walkTested
                checker
                { state with
                    TestedBefore = testedType :: state.TestedBefore
                }
                conditionalTypeNode.falseType
        else
            walk conditionalTypeNode.trueType @ walk conditionalTypeNode.falseType
    | Ts.SyntaxKind.TypeReference ->
        match (node :?> Ts.TypeReferenceNode).typeArguments with
        | None -> []
        | Some typeArguments ->
            let typeArguments = Seq.toList typeArguments
            let fromArguments = typeArguments |> List.collect walk

            if typeArguments |> List.exists (isTested state.Names) then
                fromArguments @ walkTestedAlias checker state node typeArguments
            else
                fromArguments
    | _ -> []

and private walkTestedAlias
    (checker: Ts.TypeChecker)
    (state: TestedWalk)
    (node: Ts.TypeNode)
    (typeArguments: Ts.TypeNode list)
    : Ts.TypeNode list
    =
    match typeAliasDeclarationOf checker node with
    | None -> []
    | Some aliasDeclaration ->
        let aliasNames =
            aliasParametersBoundToTested state.Names aliasDeclaration typeArguments

        if aliasNames.IsEmpty then
            []
        else
            let names = String.concat "," aliasNames

            let key =
                $"{aliasDeclaration.pos}:{aliasDeclaration.getSourceFile().fileName}:{names}"

            if state.Visited.Contains key then
                []
            else
                walkTested
                    checker
                    { state with
                        Visited = state.Visited.Add key
                        Names = aliasNames
                    }
                    aliasDeclaration.``type``

let private testedTypes
    (checker: Ts.TypeChecker)
    (typeParameterName: string)
    (returnType: Ts.TypeNode)
    : Ts.TypeNode list
    =
    walkTested
        checker
        {
            Visited = Set.empty
            Names = Set.singleton typeParameterName
            TestedBefore = []
        }
        returnType
    |> List.distinctBy checker.getTypeFromTypeNode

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

let private typeId (typ: Ts.Type) : int = typ?id

type private Walk =
    {
        Root: string
        Visiting: Map<int, string>
        Depth: int
    }

let private typeArgumentsOf (checker: Ts.TypeChecker) (typ: Ts.Type) : Ts.Type list =
    match typ.aliasTypeArguments with
    | Some typeArguments -> Seq.toList typeArguments
    | None ->
        // ObjectFlags.Reference
        if not (isNull typ?objectFlags) && (unbox<int> typ?objectFlags &&& 4) <> 0 then
            checker.getTypeArguments (typ :?> Ts.TypeReference) |> Seq.toList
        else
            []

let rec private typeNamePart (checker: Ts.TypeChecker) (typ: Ts.Type) : string =
    let declaredName =
        typ.aliasSymbol
        |> Option.orElse (Option.ofObj typ.symbol)
        |> Option.map _.name
        |> Option.filter (fun name -> not (name.StartsWith "__"))

    match declaredName, typ.flags with
    | Some name, _ ->
        String.capitalizeFirstLetter (Naming.sanitizeTypeName name)
        + (typeArgumentsOf checker typ
           |> List.map (typeNamePart checker)
           |> String.concat "")
    | None, HasTypeFlags Ts.TypeFlags.Void
    | None, HasTypeFlags Ts.TypeFlags.Undefined -> ""
    | None, HasTypeFlags Ts.TypeFlags.Any -> "Any"
    | None, HasTypeFlags Ts.TypeFlags.Unknown -> "Unknown"
    | None, HasTypeFlags Ts.TypeFlags.String -> "String"
    | None, HasTypeFlags Ts.TypeFlags.Number -> "Number"
    | None, HasTypeFlags Ts.TypeFlags.Boolean -> "Boolean"
    | None, HasTypeFlags Ts.TypeFlags.Null -> "Null"
    | None, HasTypeFlags Ts.TypeFlags.Never -> "Never"
    | None, HasTypeFlags Ts.TypeFlags.Union -> "Union"
    | None, HasTypeFlags Ts.TypeFlags.Intersection -> "Intersection"
    | None, HasTypeFlags Ts.TypeFlags.Object ->
        if
            (checker.getPropertiesOfType typ).Count = 0
            && (checker.getSignaturesOfType (typ, Ts.SignatureKind.Call)).Count = 0
        then
            ""
        else
            "Object"
    | None, _ -> "Type"

let rec private argumentNesting (checker: Ts.TypeChecker) (budget: int) (typ: Ts.Type) : int =
    if budget = 0 then
        0
    else
        match typeArgumentsOf checker typ, typ.flags with
        | [], HasTypeFlags Ts.TypeFlags.Union
        | [], HasTypeFlags Ts.TypeFlags.Intersection ->
            (typ :?> Ts.UnionOrIntersectionType).types
            |> Seq.map (argumentNesting checker (budget - 1))
            |> Seq.fold max 0
        | [], _ -> 0
        | typeArguments, _ ->
            1
            + (typeArguments
               |> List.map (argumentNesting checker (budget - 1))
               |> List.fold max 0)

// `resolves: MakeMatchers<Promise<R>, T>` is a new instantiation at every level
let private isExpanded (checker: Ts.TypeChecker) (walk: Walk) (typ: Ts.Type) =
    let nesting =
        typ.aliasTypeArguments
        |> Option.map Seq.toList
        |> Option.defaultValue []
        |> List.map (argumentNesting checker (maxArgumentNesting + 2))
        |> List.fold max 0

    nesting <= maxArgumentNesting && walk.Depth + 1 < maxDepth

type private Identity =
    {
        Id: string
        Name: string option
        Module: string option
    }

let private isLibraryDeclared (symbol: Ts.Symbol) =
    symbol.declarations
    |> Option.bind Seq.tryHead
    |> Option.exists (fun declaration ->
        isLanguageLibraryFile (declaration.getSourceFile().fileName)
    )

let rec private isLiteralKeys (typ: Ts.Type) =
    match typ.flags with
    | HasTypeFlags Ts.TypeFlags.Union ->
        (typ :?> Ts.UnionOrIntersectionType).types |> Seq.forall isLiteralKeys
    | HasTypeFlags Ts.TypeFlags.StringLiteral
    | HasTypeFlags Ts.TypeFlags.NumberLiteral -> true
    | _ -> false

let private aliasArgumentsOf (typ: Ts.Type) : Ts.Type list =
    typ.aliasTypeArguments |> Option.map Seq.toList |> Option.defaultValue []

let private declaredOwnerOf (typ: Ts.Type) : Ts.Symbol option =
    match typ.aliasSymbol with
    | Some aliasSymbol -> Some aliasSymbol
    | None when isInterfaceOrClass typ -> Some typ.symbol
    | None -> None
    |> Option.filter (not << isLibraryDeclared)

let private utilityIdentityOf
    (checker: Ts.TypeChecker)
    (utilitySymbol: Ts.Symbol)
    (typ: Ts.Type)
    : Identity option
    =
    let arguments = aliasArgumentsOf typ

    arguments
    |> List.tryPick (fun argument ->
        declaredOwnerOf argument |> Option.map (fun owner -> argument, owner)
    )
    |> Option.map (fun (ownerArgument, owner) ->
        let nameParts =
            arguments
            |> List.filter (not << isLiteralKeys)
            |> List.collect (fun argument ->
                if typeId argument = typeId ownerArgument then
                    typeArgumentsOf checker argument
                else
                    [ argument ]
            )
            |> List.map (typeNamePart checker)
            |> String.concat ""

        let utility =
            String.capitalizeFirstLetter (Naming.sanitizeTypeName utilitySymbol.name)

        {
            Id = $"instantiation:{typeId typ}"
            Name =
                Some(
                    if nameParts = "" then
                        utility
                    else
                        $"{utility}Of{nameParts}"
                )
            Module = Some owner.name
        }
    )

let private identityOf
    (checker: Ts.TypeChecker)
    (walk: Walk)
    (name: string option)
    (typ: Ts.Type)
    : Identity
    =
    let anonymous =
        {
            Id = $"{walk.Root}|{typeId typ}"
            Name = name
            Module = None
        }

    match typ.aliasSymbol with
    | Some aliasSymbol when isLibraryDeclared aliasSymbol ->
        utilityIdentityOf checker aliasSymbol typ |> Option.defaultValue anonymous
    | Some aliasSymbol ->
        let arguments =
            aliasArgumentsOf typ |> List.map (typeNamePart checker) |> String.concat ""

        {
            Id = $"instantiation:{typeId typ}"
            Name =
                Some(
                    "Of"
                    + (if arguments = "" then
                           "Void"
                       else
                           arguments)
                )
            Module = Some aliasSymbol.name
        }
    | None -> anonymous

let private partIdentityOf
    (checker: Ts.TypeChecker)
    (walk: Walk)
    (aliasSymbol: Ts.Symbol)
    (part: Ts.Type)
    : Identity option
    =
    if isLibraryDeclared aliasSymbol then
        utilityIdentityOf checker aliasSymbol part
    else
        Some(identityOf checker walk None part)

let private propertyNamesOf (checker: Ts.TypeChecker) (typ: Ts.Type) : Set<string> =
    checker.getPropertiesOfType typ |> Seq.map _.name |> set

let private isEmptyPart (checker: Ts.TypeChecker) (part: Ts.Type) =
    (checker.getPropertiesOfType part).Count = 0
    && (checker.getSignaturesOfType (part, Ts.SignatureKind.Call)).Count = 0
    && (checker.getIndexInfosOfType part).Count = 0

// F# does not merge the members two inherited interfaces declare under one name
let private isAlonePart (checker: Ts.TypeChecker) (parts: Ts.Type list) (part: Ts.Type) =
    let names = propertyNamesOf checker part

    parts
    |> List.filter (fun other -> typeId other <> typeId part)
    |> List.forall (fun other -> Set.intersect names (propertyNamesOf checker other) |> Set.isEmpty)

let private isInheritableAliasPart
    (checker: Ts.TypeChecker)
    (selfAlias: Ts.Symbol)
    (parts: Ts.Type list)
    (part: Ts.Type)
    =
    parts.Length > 1
    && not (isSelf selfAlias part)
    && (checker.getSignaturesOfType (part, Ts.SignatureKind.Call)).Count = 0
    && (checker.getIndexInfosOfType part).Count = 0
    && isAlonePart checker parts part

let private sharedPartAlias
    (checker: Ts.TypeChecker)
    (selfAlias: Ts.Symbol)
    (parts: Ts.Type list)
    (part: Ts.Type)
    : Ts.Symbol option
    =
    part.aliasSymbol
    |> Option.filter (fun _ ->
        not (aliasArgumentsOf part).IsEmpty
        && isInheritableAliasPart checker selfAlias parts part
    )

let private isTypeLiteralAliasDeclaration (declaration: Ts.Declaration) =
    declaration.kind = Ts.SyntaxKind.TypeAliasDeclaration
    && (let aliasDeclaration = declaration :?> Ts.TypeAliasDeclaration
        let aliased = removeParenthesizedType aliasDeclaration.``type``

        aliasDeclaration.typeParameters.IsNone
        && aliased.kind = Ts.SyntaxKind.TypeLiteral
        && (aliased :?> Ts.TypeLiteralNode).members.Count > 0)

type private ReadContext =
    {
        Reader: ITypeScriptReader
        ContextNode: Ts.Node
        SelfAlias: Ts.Symbol
    }

let private isGeneratedDeclaration (context: ReadContext) (declaration: Ts.Declaration) =
    let fileName = declaration.getSourceFile().fileName

    match context.Reader.PackageContext with
    | Some packageContext -> (packageContext.TryFindPackage fileName).IsSome
    | None -> fileName = context.ContextNode.getSourceFile().fileName

let private isDeclaredAliasPart (context: ReadContext) (parts: Ts.Type list) (part: Ts.Type) =
    part.aliasSymbol
    |> Option.exists (fun aliasSymbol ->
        (aliasArgumentsOf part).IsEmpty
        && (aliasSymbol.declarations
            |> Option.bind Seq.tryHead
            |> Option.exists (fun declaration ->
                isTypeLiteralAliasDeclaration declaration
                && isGeneratedDeclaration context declaration
            ))
        && isInheritableAliasPart context.Reader.checker context.SelfAlias parts part
    )

let private readTypeAt (context: ReadContext) (typ: Ts.Type) =
    tryReadSynthesizedType
        context.Reader
        (enclosingDeclarationOf context.ContextNode)
        context.ContextNode
        typ

let rec private readResolved
    (context: ReadContext)
    (walk: Walk)
    (name: string option)
    (typ: Ts.Type)
    : GlueType
    =
    match typ.flags with
    | HasTypeFlags Ts.TypeFlags.Intersection -> readObject context walk name typ
    | HasTypeFlags Ts.TypeFlags.Object when not (isInterfaceOrClass typ) ->
        readObject context walk name typ
    | _ ->
        readTypeAt context typ
        |> Option.defaultValue (GlueType.Primitive GluePrimitive.Any)

and private readObject
    (context: ReadContext)
    (walk: Walk)
    (name: string option)
    (typ: Ts.Type)
    : GlueType
    =
    readObjectAs context walk (identityOf context.Reader.checker walk name typ) typ

and private readObjectAs
    (context: ReadContext)
    (walk: Walk)
    (identity: Identity)
    (typ: Ts.Type)
    : GlueType
    =
    let reader = context.Reader
    let checker = reader.checker

    let walk =
        { walk with
            Visiting = walk.Visiting.Add(typeId typ, identity.Id)
        }

    let parts =
        match typ.flags with
        | HasTypeFlags Ts.TypeFlags.Intersection ->
            (typ :?> Ts.UnionOrIntersectionType).types |> Seq.toList
        | _ -> [ typ ]

    let parts = parts |> List.filter (not << isEmptyPart checker)

    let readShared (part: Ts.Type) =
        sharedPartAlias checker context.SelfAlias parts part
        |> Option.bind (fun aliasSymbol -> partIdentityOf checker walk aliasSymbol part)
        |> Option.map (fun identity -> readObjectAs context walk identity part)
        |> Option.filter (
            function
            | GlueType.IntersectionOfReferences { Members = _ :: _ } -> true
            | _ -> false
        )

    let readReference (part: Ts.Type) =
        if isInterfaceOrClass part || isDeclaredAliasPart context parts part then
            readTypeAt context part
            |> Option.filter (
                function
                | GlueType.TypeReference _ -> true
                | _ -> false
            )
        else
            readShared part

    let readParts = parts |> List.map (fun part -> part, readReference part)

    let references = readParts |> List.choose snd

    let flattened = readParts |> List.filter (snd >> Option.isNone) |> List.map fst

    let members =
        flattened
        |> List.collect (checker.getPropertiesOfType >> Seq.toList)
        |> List.distinctBy _.name
        |> List.collect (fun property ->
            let read =
                match property.declarations with
                | Some declarations when declarations.Count = 1 ->
                    readInstantiatedMember reader context.ContextNode property declarations.[0]
                | _ ->
                    readPropertyWithoutDeclaration reader context.ContextNode property
                    |> Option.toList

            let propertyType = checker.getTypeOfSymbol property

            match read with
            | [ GlueMember.Property info ] when isSelf context.SelfAlias propertyType ->
                match walk.Visiting.TryFind(typeId propertyType) with
                | Some visitingId ->
                    [
                        GlueMember.Property
                            { info with
                                Type = GlueType.SpecializationReference visitingId
                            }
                    ]
                | None when isExpanded checker walk propertyType ->
                    let specialized =
                        readResolved context { walk with Depth = walk.Depth + 1 } None propertyType

                    [ GlueMember.Property { info with Type = specialized } ]
                | None -> read
            | read -> read
        )

    let enclosingDeclaration = enclosingDeclarationOf context.ContextNode

    let callSignatures =
        flattened
        |> List.collect (fun part ->
            checker.getSignaturesOfType (part, Ts.SignatureKind.Call) |> Seq.toList
        )
        |> List.choose (
            readSynthesizedCallSignature reader enclosingDeclaration context.ContextNode
        )

    let indexSignatures =
        flattened
        |> List.collect (checker.getIndexInfosOfType >> Seq.toList)
        |> List.choose (
            readSynthesizedIndexSignature reader enclosingDeclaration context.ContextNode
        )

    let members = members @ callSignatures @ indexSignatures

    match references, members with
    | [ GlueType.TypeReference _ as single ], [] -> single
    | _ ->
        ({
            Id = Some identity.Id
            Name = identity.Name
            Module = identity.Module
            References = references
            Members = members
        }
        : GlueIntersectionOfReferences)
        |> GlueType.IntersectionOfReferences

type private SignatureParts =
    {
        TypeParameters: Ts.TypeParameterDeclaration list
        Parameters: Ts.ParameterDeclaration list
        ReturnType: Ts.TypeNode
    }

let private signatureParts (declaration: Ts.Declaration) : SignatureParts option =
    match declaration.kind with
    | Ts.SyntaxKind.CallSignature
    | Ts.SyntaxKind.MethodSignature
    | Ts.SyntaxKind.MethodDeclaration
    | Ts.SyntaxKind.FunctionDeclaration
    | Ts.SyntaxKind.FunctionType ->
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

type private Plan =
    {
        TypeParameter: Ts.TypeParameterDeclaration
        Tested: Ts.TypeNode list
        ReturnType: Ts.TypeNode
        ReturnSymbol: Ts.Symbol
    }

let private planOf (checker: Ts.TypeChecker) (declaration: Ts.Declaration) : Plan option =
    enclosingDeclarationOf declaration
    |> Option.bind (fun _ -> signatureParts declaration)
    |> Option.bind (fun (parts: SignatureParts) ->
        referencedSymbol checker parts.ReturnType
        |> Option.bind (fun returnSymbol ->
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
                        ({
                            TypeParameter = typeParameter
                            Tested = tested
                            ReturnType = parts.ReturnType
                            ReturnSymbol = returnSymbol
                        }
                        : Plan)
                        |> Some
                else
                    None
            )
        )
    )

type private Overload =
    {
        TypeParameters: GlueTypeParameter list
        Parameters: GlueParameter list
        Type: GlueType
    }

let private withSignature (overload: Overload) (glueMember: GlueMember) =
    match glueMember with
    | GlueMember.CallSignature info ->
        GlueMember.CallSignature
            { info with
                TypeParameters = overload.TypeParameters
                Parameters = overload.Parameters
                Type = overload.Type
            }
    | GlueMember.MethodSignature info ->
        GlueMember.MethodSignature
            { info with
                TypeParameters = overload.TypeParameters
                Parameters = overload.Parameters
                Type = overload.Type
            }
    | GlueMember.Method info ->
        GlueMember.Method
            { info with
                TypeParameters = overload.TypeParameters
                Parameters = overload.Parameters
                Type = overload.Type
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
    (outerArguments: Map<string, Ts.TypeNode>)
    (declaration: Ts.Declaration)
    (plan: Plan)
    (typeParameters: GlueTypeParameter list)
    (parameters: GlueParameter list)
    : Overload list
    =
    let checker = reader.checker

    let defaults =
        (enclosingDefaults declaration, outerArguments)
        ||> Map.fold (fun bound name argument -> bound.Add(name, argument))

    let typeParameterName = identifierText plan.TypeParameter.name

    let context =
        {
            Reader = reader
            ContextNode = declaration
            SelfAlias = plan.ReturnSymbol
        }

    let returnTypeFor (argument: Ts.TypeNode) =
        let substituted =
            Deferred.substituteBoundTypeParameters
                (defaults.Add(typeParameterName, argument))
                plan.ReturnType

        let argumentType = checker.getTypeFromTypeNode argument

        let argumentName =
            argumentType.aliasSymbol
            |> Option.orElse (Option.ofObj argumentType.symbol)
            |> Option.map _.name
            |> Option.filter (fun name -> not (name.StartsWith "__"))
            |> Option.map Naming.sanitizeTypeName
            |> Option.defaultValue "Unknown"

        let walk =
            {
                Root =
                    $"{declaration.getSourceFile().fileName}:{declaration.pos}:{typeId argumentType}"
                Visiting = Map.empty
                Depth = 0
            }

        checker.getTypeFromTypeNode substituted
        |> readResolved
            context
            walk
            (Some $"{plan.ReturnSymbol.name}Of{String.capitalizeFirstLetter argumentName}")

    let otherTypeParameters =
        typeParameters
        |> List.filter (fun glueTypeParameter -> glueTypeParameter.Name <> typeParameterName)

    let overloads =
        plan.Tested
        |> List.map (fun testedType ->
            let argument = reader.ReadTypeNode testedType

            let parameters =
                parameters
                |> List.map (
                    GlueSubstitution.substituteParameter (
                        Map.ofList [ typeParameterName, argument ]
                    )
                )

            {
                TypeParameters = otherTypeParameters
                Parameters = parameters
                Type = returnTypeFor testedType
            }
        )

    let fallbackArgument =
        plan.TypeParameter.``constraint``
        |> Option.defaultWith (fun () ->
            ts.factory.createKeywordTypeNode Ts.SyntaxKind.UnknownKeyword :> Ts.TypeNode
            |> Deferred.adopt plan.ReturnType
        )

    overloads
    @ [
        {
            TypeParameters = typeParameters
            Parameters = parameters
            Type = returnTypeFor fallbackArgument
        }
    ]

let trySpecialize
    (reader: ITypeScriptReader)
    (outerArguments: Map<string, Ts.TypeNode>)
    (declaration: Ts.Declaration)
    : GlueMember list option
    =
    planOf reader.checker declaration
    |> Option.map (fun plan ->
        let declared = reader.ReadDeclaration declaration
        let typeParameters, parameters = declaredSignature declared

        overloadsOf reader outerArguments declaration plan typeParameters parameters
        |> List.map (fun overload -> withSignature overload declared)
    )

let private exportSpecifierTarget
    (checker: Ts.TypeChecker)
    (exportSpecifier: Ts.ExportSpecifier)
    : Ts.Declaration option
    =
    checker.getExportSpecifierLocalTargetSymbol exportSpecifier
    |> Option.bind (resolveAlias checker)
    |> Option.bind (fun target -> target.declarations)
    |> Option.bind Seq.tryHead
    |> Option.filter (fun declaration -> declaration.kind = Ts.SyntaxKind.FunctionDeclaration)

let private withName (name: string) (glueMember: GlueMember) =
    match glueMember with
    | GlueMember.Method info -> GlueMember.Method { info with Name = name }
    | GlueMember.MethodSignature info -> GlueMember.MethodSignature { info with Name = name }
    | glueMember -> glueMember

let private trySpecializeExportSpecifier
    (reader: ITypeScriptReader)
    (declaration: Ts.Declaration)
    : GlueMember list option
    =
    let exportSpecifier = declaration :?> Ts.ExportSpecifier

    exportSpecifierTarget reader.checker exportSpecifier
    |> Option.bind (trySpecialize reader Map.empty)
    |> Option.map (List.map (withName (moduleExportNameText exportSpecifier.name)))

let readMember (reader: ITypeScriptReader) (declaration: Ts.Declaration) : GlueMember list =
    match declaration.kind with
    | Ts.SyntaxKind.ExportSpecifier -> trySpecializeExportSpecifier reader declaration
    | _ -> trySpecialize reader Map.empty declaration
    |> Option.defaultWith (fun () -> [ reader.ReadDeclaration declaration ])

let private declaredSignatureOfValue
    (checker: Ts.TypeChecker)
    (typeNode: Ts.TypeNode)
    : Ts.Declaration option
    =
    let typ = checker.getTypeFromTypeNode typeNode

    let isOnlyCallable =
        Seq.isEmpty (typ.getProperties ())
        && Seq.isEmpty (checker.getSignaturesOfType (typ, Ts.SignatureKind.Construct))

    match checker.getSignaturesOfType (typ, Ts.SignatureKind.Call) |> Seq.toList with
    | [ signature ] when isOnlyCallable ->
        signature.declaration
        |> Option.map (fun declaration -> unbox<Ts.Declaration> declaration)
        |> Option.filter (fun declaration ->
            checker.getSignatureFromDeclaration (unbox declaration)
            |> Option.exists (fun declared -> obj.ReferenceEquals(declared, signature))
        )
    | _ -> None

let private signatureOfTypeNode
    (checker: Ts.TypeChecker)
    (typeNode: Ts.TypeNode)
    : Ts.Declaration option
    =
    let typeNode = removeParenthesizedType typeNode

    match typeNode.kind with
    | Ts.SyntaxKind.FunctionType -> Some(unbox<Ts.Declaration> typeNode)
    | Ts.SyntaxKind.TypeQuery -> declaredSignatureOfValue checker typeNode
    | _ -> None

let private callSignaturesOf
    (reader: ITypeScriptReader)
    (declaration: Ts.Declaration)
    : GlueCallSignature list option
    =
    planOf reader.checker declaration
    |> Option.map (fun plan ->
        let signature = unbox<Ts.SignatureDeclarationBase> declaration

        overloadsOf
            reader
            Map.empty
            declaration
            plan
            (readMemberTypeParameters reader signature.typeParameters)
            (reader.ReadParameters signature.parameters)
        |> List.map (fun overload ->
            ({
                TypeParameters = overload.TypeParameters
                Parameters = overload.Parameters
                Type = overload.Type
            }
            : GlueCallSignature)
        )
    )

let private specializeFunction
    (reader: ITypeScriptReader)
    (declaration: Ts.Declaration)
    (plan: Plan)
    (info: GlueFunctionDeclaration)
    : GlueFunctionDeclaration list
    =
    overloadsOf reader Map.empty declaration plan info.TypeParameters info.Parameters
    |> List.map (fun overload ->
        { info with
            TypeParameters = overload.TypeParameters
            Parameters = overload.Parameters
            Type = overload.Type
        }
    )

let private specializeVariable
    (reader: ITypeScriptReader)
    (statement: Ts.Node)
    (info: GlueVariable)
    : GlueVariable option
    =
    (statement :?> Ts.VariableStatement).declarationList.declarations
    |> Seq.tryHead
    |> Option.bind (fun declaration -> declaration.``type``)
    |> Option.bind (signatureOfTypeNode reader.checker)
    |> Option.bind (callSignaturesOf reader)
    |> Option.map (fun signatures ->
        { info with
            Type =
                GlueType.TypeLiteral
                    {
                        Members = signatures |> List.map GlueMember.CallSignature
                        Id = None
                    }
        }
    )

let private readExportSpecifier
    (reader: ITypeScriptReader)
    (exportSpecifier: Ts.ExportSpecifier)
    : GlueType list option
    =
    exportSpecifierTarget reader.checker exportSpecifier
    |> Option.bind (fun target ->
        planOf reader.checker target
        |> Option.bind (fun plan ->
            match reader.ReadNode target with
            | GlueType.FunctionDeclaration info ->
                specializeFunction reader target plan info
                |> List.map (fun overload ->
                    let overload = GlueType.FunctionDeclaration overload

                    match exportSpecifier.propertyName with
                    | Some _ ->
                        ({
                            Name = moduleExportNameText exportSpecifier.name
                            Declaration = overload
                            ModulePath = []
                        }
                        : GlueReExport)
                        |> GlueType.ReExport
                    | None -> overload
                )
                |> Some
            | _ -> None
        )
    )

let readStatement (reader: ITypeScriptReader) (statement: Ts.Node) : GlueType list =
    if statement.kind = Ts.SyntaxKind.ExportSpecifier then
        readExportSpecifier reader (statement :?> Ts.ExportSpecifier)
        |> Option.defaultWith (fun () -> [ reader.ReadNode statement ])
    else
        let declaration = statement :?> Ts.Declaration
        let plan = planOf reader.checker declaration
        let declared = reader.ReadNode statement

        match plan, declared with
        | Some plan, GlueType.FunctionDeclaration info ->
            specializeFunction reader declaration plan info
            |> List.map GlueType.FunctionDeclaration
        | Some plan, GlueType.ExportDefault(GlueType.FunctionDeclaration info) ->
            specializeFunction reader declaration plan info
            |> List.map (GlueType.FunctionDeclaration >> GlueType.ExportDefault)
        | None, GlueType.Variable info when statement.kind = Ts.SyntaxKind.VariableStatement ->
            specializeVariable reader statement info
            |> Option.defaultValue info
            |> GlueType.Variable
            |> List.singleton
        | _ -> [ declared ]
