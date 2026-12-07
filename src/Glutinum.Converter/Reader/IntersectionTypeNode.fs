module Glutinum.Converter.Reader.IntersectionTypeNode

open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types
open TypeScript
open Fable.Core.JsInterop
open Glutinum.Converter.Reader.Utils
open Glutinum.Converter.Reader.MemberTypes

let rec private isWithin (ancestor: Ts.Node) (node: Ts.Node) =
    not (isNull node)
    && (obj.ReferenceEquals(node, ancestor) || isWithin ancestor node.parent)

let private typeArgumentsByName
    (declaration: Ts.Declaration)
    (reference: Ts.TypeReferenceNode)
    : Map<string, Ts.TypeNode>
    =
    let typeParameters: Ts.NodeArray<Ts.TypeParameterDeclaration> option =
        declaration?typeParameters

    let typeArguments =
        reference.typeArguments |> Option.map Seq.toList |> Option.defaultValue []

    typeParameters
    |> Option.map Seq.toList
    |> Option.defaultValue []
    |> List.indexed
    |> List.choose (fun (index, typeParameter) ->
        List.tryItem index typeArguments
        |> Option.map (fun argument -> identifierText typeParameter.name, argument)
    )
    |> Map.ofList

let private outerArgumentsOf
    (checker: Ts.TypeChecker)
    (intersectionTypeNode: Ts.IntersectionTypeNode)
    (signatureDeclaration: Ts.Node)
    : Map<string, Ts.TypeNode> option
    =
    intersectionTypeNode.types
    |> Seq.toList
    |> List.tryPick (fun constituent ->
        if
            constituent.kind = Ts.SyntaxKind.TypeReference
            && (unbox<Ts.Node> constituent).pos >= 0
        then
            let reference = constituent :?> Ts.TypeReferenceNode

            symbolAtLocation checker !!reference.typeName
            |> Option.bind (resolveAlias checker)
            |> Option.bind (fun symbol -> symbol.declarations)
            |> Option.bind (
                Seq.tryFind (fun declaration -> isWithin declaration signatureDeclaration)
            )
            |> Option.map (fun declaration -> typeArgumentsByName declaration reference)
        else
            None
    )

let private readIntersectionConstituents
    (reader: ITypeScriptReader)
    (typeNode: Ts.TypeNode)
    : GlueType
    =
    let checker = reader.checker

    let intersectionTypeNode = typeNode :?> Ts.IntersectionTypeNode

    let unionOrIntersectionType =
        checker.getTypeAtLocation intersectionTypeNode :?> Ts.UnionOrIntersectionType

    reader.InProgress.Intersections.Add unionOrIntersectionType

    use _guard =
        { new System.IDisposable with
            member _.Dispose() =
                reader.InProgress.Intersections.RemoveAt(reader.InProgress.Intersections.Count - 1)
        }

    let properties =
        let computedProperties =
            if unionOrIntersectionType.isUnion () then
                unionOrIntersectionType.types
                |> Seq.toList
                |> List.map (checker.getPropertiesOfType >> Seq.toList)
                |> List.concat
                |> List.distinct

            else
                match unionOrIntersectionType.getProperties () |> Seq.toList with
                // `DeepPartial<Registry[T]> & Properties<T>`: the checker gives up on the
                // deferred part, the members of the others are still known
                | [] when (unbox<Ts.Node> intersectionTypeNode).pos >= 0 ->
                    intersectionTypeNode.types
                    |> Seq.toList
                    |> List.collect (fun constituent ->
                        checker.getTypeAtLocation (constituent :> Ts.Node)
                        |> checker.getPropertiesOfType
                        |> Seq.toList
                    )
                    |> List.distinctBy (fun property -> property.name)
                | properties -> properties

        // `MapEventType[T] & Object`: every object is already an `Object`
        let isObjectMember (property: Ts.Symbol) =
            match property.declarations with
            | Some declarations when declarations.Count > 0 ->
                declarations
                |> Seq.forall (fun declaration ->
                    let parent = declaration.parent

                    not (isNull (box parent))
                    && parent.kind = Ts.SyntaxKind.InterfaceDeclaration
                    && (parent :?> Ts.InterfaceDeclaration).name.text = "Object"
                    && (String.normalizePath (declaration.getSourceFile().fileName)).Contains
                        "/lib.es"
                )
            | _ -> false

        computedProperties
        |> List.filter (isObjectMember >> not)
        |> List.choose (fun property ->
            match property.declarations with
            | Some declarations ->
                if declarations.Count = 1 then
                    Some(Single(property, declarations.[0]))
                // `type` declared by the dataset options of every chart type: the checker
                // knows the type of the merged property
                elif
                    declarations
                    |> Seq.forall (fun declaration ->
                        declaration.kind = Ts.SyntaxKind.PropertySignature
                        || declaration.kind = Ts.SyntaxKind.PropertyDeclaration
                    )
                then
                    Some(WithoutDeclaration property)
                else
                    Some ForceAny
            | None -> Some(WithoutDeclaration property)
        )

    // `{ new (...args: any[]): any } & typeof Class` describes the class itself, reading its
    // members would end up in an infinite loop
    let intersectsATypeQuery =
        intersectionTypeNode.types
        |> Seq.exists (fun constituent -> constituent.kind = Ts.SyntaxKind.TypeQuery)

    // An interface inheriting every constituent keeps their overloads, flattening the members
    // into one type does not, so it is only worth it when a constituent can't be inherited
    let everyConstituentIsAReference =
        intersectionTypeNode.types
        |> Seq.forall (fun constituent -> constituent.kind = Ts.SyntaxKind.TypeReference)

    // We can't create a contract for some of the properties
    // they would eiher end-up in a infinite loop or they are don't
    // have a equivalent in F#
    let hasUnsupportedProperties =
        intersectsATypeQuery
        || properties
           |> List.exists (fun property ->
               match property with
               | ForceAny -> true
               | WithoutDeclaration _ -> false
               | Single(_, declaration) ->
                   everyConstituentIsAReference
                   && declaration.kind = Ts.SyntaxKind.MethodDeclaration
           )

    // The signature of `IRouterHandler<this>` is the declared one with `T` substituted
    let readSynthesizedSignature (signature: Ts.Signature) =
        let synthesized: Ts.Node option =
            checker?signatureToSignatureDeclaration (
                signature,
                Ts.SyntaxKind.CallSignature,
                typeNode,
                typeNodeBuilderFlags
            )

        match synthesized with
        | Some declaration ->
            // The type parameters of the signature enclose the callbacks of its
            // parameters, the intersection encloses the signature
            declaration?parent <- typeNode

            withSyntheticContext
                reader
                declaration
                (fun () -> Some(reader.ReadDeclaration(declaration :?> Ts.Declaration)))
        | None -> None

    // `IRouterHandler<T> & ((...handlers: Handler[]) => T)`: the intersection is callable
    let callSignatures =
        if unionOrIntersectionType.isUnion () then
            []
        else
            checker.getSignaturesOfType (unionOrIntersectionType, Ts.SignatureKind.Call)
            |> Seq.toList
            |> List.collect (fun signature ->
                let original: Ts.Node = !!signature.declaration

                let specialized =
                    if
                        not (isNull original)
                        && original.kind = Ts.SyntaxKind.CallSignature
                        && original.pos >= 0
                    then
                        let isInstantiated =
                            checker.getSignatureFromDeclaration (unbox original)
                            |> Option.forall (fun declared ->
                                not (obj.ReferenceEquals(declared, signature))
                            )

                        match outerArgumentsOf checker intersectionTypeNode original with
                        | Some outerArguments ->
                            reader.TrySpecialize(original :?> Ts.Declaration, outerArguments)
                        | None when isInstantiated -> None
                        | None -> reader.TrySpecialize(original :?> Ts.Declaration, Map.empty)
                    else
                        None

                match specialized with
                | Some overloads -> overloads
                | None -> readSynthesizedSignature signature |> Option.toList
            )

    if hasUnsupportedProperties then
        // F# has no intersection, an interface can still inherit each constituent
        let references =
            intersectionTypeNode.types
            |> Seq.toList
            |> List.map (fun constituent ->
                if constituent.kind = Ts.SyntaxKind.TypeReference then
                    reader.ReadTypeNode constituent
                else
                    GlueType.Discard
            )

        let isReference =
            function
            | GlueType.TypeReference _ -> true
            | _ -> false

        let literalMembers =
            intersectionTypeNode.types
            |> Seq.toList
            |> List.collect (fun constituent ->
                if constituent.kind = Ts.SyntaxKind.TypeLiteral then
                    match reader.ReadTypeNode constituent with
                    | GlueType.TypeLiteral typeLiteral -> typeLiteral.Members
                    | _ -> []
                else
                    []
            )

        let inheritable =
            references |> List.filter (fun reference -> not (reference = GlueType.Discard))

        if not inheritable.IsEmpty && inheritable |> List.forall isReference then
            GlueType.IntersectionOfReferences
                {
                    Id = None
                    Name = None
                    Module = None
                    References = inheritable
                    Members = literalMembers
                }
        else
            GlueType.Primitive GluePrimitive.Any
    else
        let members =
            withInProgress
                reader.InProgress.Landing
                (typeNode :> Ts.Node)
                (fun () ->
                    properties
                    |> List.collect (
                        function
                        | Single(property, declaration) ->
                            readInstantiatedMember reader typeNode property declaration
                        | WithoutDeclaration property ->
                            readPropertyWithoutDeclaration reader typeNode property
                            |> Option.toList
                        | ForceAny -> failwith "Should not happen here"
                    )
                )

        // `getProperties` leaves the index signatures out, the type literals declare them
        let indexSignatures =
            intersectionTypeNode.types
            |> Seq.toList
            |> List.collect (fun constituent ->
                if constituent.kind = Ts.SyntaxKind.TypeLiteral then
                    (constituent :?> Ts.TypeLiteralNode).members
                    |> Seq.toList
                    |> List.filter (fun element -> element.kind = Ts.SyntaxKind.IndexSignature)
                    |> List.map reader.ReadDeclaration
                else
                    []
            )

        GlueType.IntersectionType(members @ callSignatures @ indexSignatures)

/// `DateArg<Date> & {}` is `DateArg<Date>`, the empty type literal only bars `null`
let readIntersectionType (reader: ITypeScriptReader) (typeNode: Ts.TypeNode) : GlueType =
    let isEmptyTypeLiteral (constituent: Ts.TypeNode) =
        constituent.kind = Ts.SyntaxKind.TypeLiteral
        && (constituent :?> Ts.TypeLiteralNode).members.Count = 0

    let constituents =
        (typeNode :?> Ts.IntersectionTypeNode).types
        |> Seq.filter (not << isEmptyTypeLiteral)
        |> Seq.toList

    match constituents with
    | [ single ] -> reader.ReadTypeNode single
    | _ -> readIntersectionConstituents reader typeNode
