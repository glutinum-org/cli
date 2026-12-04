module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("operatorText", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member operatorText (operator: SyntaxKind) : string = nativeOnly
    [<Import("operatorText", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member operatorText (operator: string) : string = nativeOnly

[<RequireQualifiedAccess>]
type SyntaxKind =
    | EqualsToken = 64
    | PlusEqualsToken = 65

type CompoundAssignmentOperator =
    SyntaxKind

[<RequireQualifiedAccess>]
[<Erase>]
type AssignmentOperator =
    | Case1 of SyntaxKind
    | Case2 of CompoundAssignmentOperator
    | Case3 of string

    [<Emit("$0")>]
    static member op_Implicit(value: SyntaxKind) : AssignmentOperator = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: SyntaxKind) : AssignmentOperator = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: string) : AssignmentOperator = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string) : AssignmentOperator = nativeOnly

    /// Unchecked, the value as <c>Case1</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase1: SyntaxKind = nativeOnly

    /// Unchecked, the value as <c>Case2</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase2: CompoundAssignmentOperator = nativeOnly

    /// Unchecked, the value as <c>Case3</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase3: string = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
