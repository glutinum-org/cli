module Glutinum.Converter.Reader.TypeScriptReader

open TypeScript
open Glutinum.Converter.GlueAST
open Glutinum.Converter.Reader.Types
open Glutinum.Converter.Reader.ClassDeclaration
open Glutinum.Converter.Reader.EnumDeclaration
open Glutinum.Converter.Reader.FunctionDeclaration
open Glutinum.Converter.Reader.IndexedAccessType
open Glutinum.Converter.Reader.InterfaceDeclaration
open Glutinum.Converter.Reader.MappedTypeNode
open Glutinum.Converter.Reader.ModuleDeclaration
open Glutinum.Converter.Reader.Declaration
open Glutinum.Converter.Reader.Node
open Glutinum.Converter.Reader.Parameters
open Glutinum.Converter.Reader.TypeAliasDeclaration
open Glutinum.Converter.Reader.TypeNode
open Glutinum.Converter.Reader.TypeOperatorNode
open Glutinum.Converter.Reader.TypeParameters
open Glutinum.Converter.Reader.UnionTypeNode
open Glutinum.Converter.Reader.VariableStatement
open Glutinum.Converter.Reader.ExportAssignment
open Glutinum.Converter.Reader.ExportDeclaration
open Glutinum.Converter.Reader.Documentation
open Glutinum.Converter.Reader.NamedTupleMember
open System.Collections.Generic

type TypeScriptReader(checker: Ts.TypeChecker, ?packageContext: PackageContext, ?inputFile: string)
    =
    let warnings = ResizeArray<string>()

    // Store all types in memory for later use
    // We use a list because in TypeScript, types declarations can be duplicated
    // A dictionary would only store the last declaration
    let typeMemory = ResizeArray<GlueType>()

    /// A declaration reached again through a re-export or a reference is in memory once
    let readNodes = HashSet<Ts.Node>(HashIdentity.Reference)

    let inProgress = ReadInProgress.Create()

    interface ITypeScriptReader with

        override _.checker: Ts.TypeChecker = checker

        member _.InProgress = inProgress

        member _.Warnings = warnings

        member _.TypeMemory = typeMemory

        member _.PackageContext = packageContext

        member _.InputFile = inputFile |> Option.map String.normalizePath

        member val SyntheticContext: Ts.Node option = None with get, set

        member this.ReadExportDeclaration(exportDeclaration: Ts.ExportDeclaration) : GlueType list =
            readExportDeclaration this exportDeclaration

        member this.ReadClassDeclaration(classDeclaration: Ts.ClassDeclaration) : GlueType =
            readClassDeclaration this classDeclaration

        member this.ReadEnumDeclaration(enumDeclaration: Ts.EnumDeclaration) : GlueType =
            readEnumDeclaration this enumDeclaration |> GlueType.Enum

        member this.ReadFunctionDeclaration
            (functionDeclaration: Ts.FunctionDeclaration)
            : GlueType
            =
            readFunctionDeclaration this functionDeclaration

        member this.ReadInterfaceDeclaration
            (interfaceDeclaration: Ts.InterfaceDeclaration)
            : GlueType
            =
            let glueInterface = readInterfaceDeclaration this interfaceDeclaration

            match tryReadExternalRedeclaration this interfaceDeclaration glueInterface with
            | Some glueType -> glueType
            | None -> GlueType.Interface glueInterface

        member this.ReadModuleDeclaration(moduleDeclaration: Ts.ModuleDeclaration) : GlueType =
            readModuleDeclaration this moduleDeclaration |> GlueType.ModuleDeclaration

        member _.HasRead(node: Ts.Node) : bool = readNodes.Contains node

        member this.ReadNode(node: Ts.Node) : GlueType =
            let typ = readNode this node

            if readNodes.Add node then
                typeMemory.Add(typ)

            typ

        member this.ReadTypeAliasDeclaration
            (typeAliasDeclaration: Ts.TypeAliasDeclaration)
            : GlueType
            =
            readTypeAliasDeclaration this typeAliasDeclaration

        member this.ReadTypeNode(typNode: Ts.TypeNode) : GlueType =
            (this :> ITypeScriptReader).ReadTypeNode(Some typNode)

        member this.ReadTypeNode(typNode: Ts.TypeNode option) : GlueType =
            match typNode with
            | Some typNode -> readTypeNode this typNode
            | None -> GlueType.Primitive GluePrimitive.Unit

        member this.ReadVariableStatement(variableStatement: Ts.VariableStatement) : GlueType =
            readVariableStatement this variableStatement

        member this.ReadDeclaration(declaration: Ts.Declaration) : GlueMember =
            readDeclaration this declaration

        member this.ReadMember(declaration: Ts.Declaration) : GlueMember list =
            Specialization.readMember this declaration

        member this.TrySpecialize
            (declaration: Ts.Declaration, outerArguments: Map<string, Ts.TypeNode>)
            : GlueMember list option
            =
            Specialization.trySpecialize this outerArguments declaration

        member this.ReadStatement(statement: Ts.Node) : GlueType list =
            Specialization.readStatement this statement

        member this.ReadParameters
            (parameters: Ts.NodeArray<Ts.ParameterDeclaration>)
            : GlueParameter list
            =
            readParameters this parameters

        member this.ReadUnionTypeNode(unionType: Ts.UnionTypeNode) : GlueType =
            readUnionTypeNode this unionType

        member this.ReadTypeOperatorNode(node: Ts.TypeOperatorNode) : GlueType =
            readTypeOperatorNode this node

        member this.ReadIndexedAccessType(declaration: Ts.IndexedAccessType) : GlueType =
            readIndexedAccessType this declaration

        member this.ReadTypeParameters
            (typeParametersOpt: Ts.NodeArray<Ts.TypeParameterDeclaration> option)
            : GlueTypeParameter list
            =
            readTypeParameters this typeParametersOpt

        member this.ReadExportAssignment(exportAssignment: Ts.ExportAssignment) : GlueType =
            readExportAssignment this exportAssignment

        member this.ReadDocumentationFromSignature(declaration: Ts.Declaration) : GlueComment list =
            readDocumentationForSignature this declaration

        member this.ReadDocumentationFromNode(node: Ts.Node) : GlueComment list =
            readDocumentationForNode this node

        member this.ReadNamedTupleMember(namedTupleMember: Ts.NamedTupleMember) : GlueType =
            readNamedTupleMember this namedTupleMember

        member this.ReadMappedTypeNode(declaration: Ts.MappedTypeNode) : GlueType =
            readMappedTypeNode this declaration
