module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Types NuGet package to your project
open Glutinum.Types.TypeScript

type RegExp = Text.RegularExpressions.Regex

[<AllowNullLiteral>]
[<Interface>]
type SerializedObject =
    [<EmitIndexer>]
    abstract member Item: key: string -> Serialized with get, set
    [<Emit("Object.fromEntries($0)")>]
    static member Create (entries: seq<string * Serialized>) : SerializedObject = nativeOnly

[<RequireQualifiedAccess>]
[<Erase>]
type Serialized =
    | Case1 of unit
    | Case2 of bool
    | Case3 of float
    | Case4 of string
    | Case5 of bool
    | Case6 of float
    | Case7 of string
    | Case8 of Date
    | Case9 of RegExp
    | Case10 of ResizeArray<Serialized>
    | Case11 of SerializedObject

    [<Emit("$0")>]
    static member op_Implicit(value: unit) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: unit) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: bool) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: bool) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: float) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: float) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: string) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: Date) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: Date) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: RegExp) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: RegExp) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: ResizeArray<Serialized>) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: ResizeArray<Serialized>) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: SerializedObject) : Serialized = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: SerializedObject) : Serialized = nativeOnly

    /// Unchecked, the value as <c>Case1</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase1: unit = nativeOnly

    /// Unchecked, the value as <c>Case2</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase2: bool = nativeOnly

    /// Unchecked, the value as <c>Case3</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase3: float = nativeOnly

    /// Unchecked, the value as <c>Case4</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase4: string = nativeOnly

    /// Unchecked, the value as <c>Case5</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase5: bool = nativeOnly

    /// Unchecked, the value as <c>Case6</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase6: float = nativeOnly

    /// Unchecked, the value as <c>Case7</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase7: string = nativeOnly

    /// Unchecked, the value as <c>Case8</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase8: Date = nativeOnly

    /// Unchecked, the value as <c>Case9</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase9: RegExp = nativeOnly

    /// Unchecked, the value as <c>Case10</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase10: ResizeArray<Serialized> = nativeOnly

    /// Unchecked, the value as <c>Case11</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase11: SerializedObject = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
