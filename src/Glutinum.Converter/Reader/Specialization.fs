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

let rec private walkTested
    (checker: Ts.TypeChecker)
    (visited: Set<string>)
    (names: Set<string>)
    (node: Ts.TypeNode)
    : Ts.TypeNode list
    =
    let walk = walkTested checker visited names

    match node.kind with
    | Ts.SyntaxKind.ParenthesizedType -> walk (removeParenthesizedType node)
    | Ts.SyntaxKind.UnionType ->
        (node :?> Ts.UnionTypeNode).types |> Seq.toList |> List.collect walk
    | Ts.SyntaxKind.IntersectionType ->
        (node :?> Ts.IntersectionTypeNode).types |> Seq.toList |> List.collect walk
    | Ts.SyntaxKind.ConditionalType ->
        let conditionalTypeNode = node :?> Ts.ConditionalTypeNode

        let tested =
            if isTested names conditionalTypeNode.checkType then
                [ conditionalTypeNode.extendsType ]
            else
                []

        tested @ walk conditionalTypeNode.trueType @ walk conditionalTypeNode.falseType
    | Ts.SyntaxKind.TypeReference ->
        match (node :?> Ts.TypeReferenceNode).typeArguments with
        | None -> []
        | Some typeArguments ->
            let typeArguments = Seq.toList typeArguments
            let fromArguments = typeArguments |> List.collect walk

            if typeArguments |> List.exists (isTested names) then
                fromArguments @ walkTestedAlias checker visited names node typeArguments
            else
                fromArguments
    | _ -> []

and private walkTestedAlias
    (checker: Ts.TypeChecker)
    (visited: Set<string>)
    (names: Set<string>)
    (node: Ts.TypeNode)
    (typeArguments: Ts.TypeNode list)
    : Ts.TypeNode list
    =
    match typeAliasDeclarationOf checker node with
    | None -> []
    | Some aliasDeclaration ->
        let aliasNames = aliasParametersBoundToTested names aliasDeclaration typeArguments

        if aliasNames.IsEmpty then
            []
        else
            let names = String.concat "," aliasNames

            let key =
                $"{aliasDeclaration.pos}:{aliasDeclaration.getSourceFile().fileName}:{names}"

            if visited.Contains key then
                []
            else
                walkTested checker (visited.Add key) aliasNames aliasDeclaration.``type``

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

// A branch tested after one of a base type is never taken
let private withoutUnreachable
    (checker: Ts.TypeChecker)
    (tested: (Ts.TypeNode * Ts.Type) list)
    : (Ts.TypeNode * Ts.Type) list
    =
    tested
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

let private testedTypes
    (checker: Ts.TypeChecker)
    (typeParameterName: string)
    (returnType: Ts.TypeNode)
    : Ts.TypeNode list
    =
    walkTested checker Set.empty (Set.singleton typeParameterName) returnType
    |> List.map removeParenthesizedType
    |> List.filter (isSpecific checker)
    |> List.map (fun node -> node, checker.getTypeFromTypeNode node)
    |> List.distinctBy snd
    |> withoutUnreachable checker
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

let private typeId (typ: Ts.Type) : int = typ?id

let private instantiationKey (walk: Walk) (typ: Ts.Type) = $"{walk.Root}|{typeId typ}"

type private ReadContext =
    {
        Reader: ITypeScriptReader
        ContextNode: Ts.Node
        SelfAlias: Ts.Symbol
    }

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
    let reader = context.Reader
    let checker = reader.checker
    let id = instantiationKey walk typ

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
            readTypeAt context part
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
                let propertyId = instantiationKey walk propertyType

                if walk.Visiting.Contains propertyId then
                    [
                        GlueMember.Property
                            { info with
                                Type = GlueType.SpecializationReference propertyId
                            }
                    ]
                elif walk.Depth + 1 < maxDepth then
                    let specialized =
                        readResolved context { walk with Depth = walk.Depth + 1 } None propertyType

                    [ GlueMember.Property { info with Type = specialized } ]
                else
                    read
            | read -> read
        )

    match references, members with
    | [ single ], [] -> single
    | _ ->
        ({
            Id = Some id
            Name = name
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

type private Plan =
    {
        TypeParameter: Ts.TypeParameterDeclaration
        Tested: Ts.TypeNode list
        ReturnType: Ts.TypeNode
        ReturnSymbol: Ts.Symbol
    }

let private planOf (checker: Ts.TypeChecker) (declaration: Ts.Declaration) : Plan option =
    signatureParts declaration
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
                Visiting = Set.empty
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

let readMember (reader: ITypeScriptReader) (declaration: Ts.Declaration) : GlueMember list =
    trySpecialize reader Map.empty declaration
    |> Option.defaultWith (fun () -> [ reader.ReadDeclaration declaration ])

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

let readStatement (reader: ITypeScriptReader) (statement: Ts.Node) : GlueType list =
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
    | _ -> [ declared ]
