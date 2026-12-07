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
    | SyntaxKindCase of SyntaxKind
    | CompoundAssignmentOperator of CompoundAssignmentOperator
    | String of string

    [<Emit("$0")>]
    static member op_Implicit(value: SyntaxKind) : AssignmentOperator = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: SyntaxKind) : AssignmentOperator = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: string) : AssignmentOperator = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string) : AssignmentOperator = nativeOnly

    /// Unchecked, the value as <c>SyntaxKindCase</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsSyntaxKindCase: SyntaxKind = nativeOnly

    /// Unchecked, the value as <c>CompoundAssignmentOperator</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCompoundAssignmentOperator: CompoundAssignmentOperator = nativeOnly

    /// Unchecked, the value as <c>String</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsString: string = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
