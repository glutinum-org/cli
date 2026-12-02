module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Types NuGet package to your project
open Glutinum.Types.TypeScript

type Nested =
    ReadonlyArray<Nested.Item>

type Tree =
    ResizeArray<Tree.Item>

[<RequireQualifiedAccess>]
[<Erase>]
type Json =
    | String of string
    | Number of float
    | Bool of bool
    | JsonArray of ResizeArray<Json>
    | Case5 of Json.Cases.Case5

    [<Emit("$0")>]
    static member op_Implicit(value: string) : Json = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string) : Json = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: float) : Json = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: float) : Json = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: bool) : Json = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: bool) : Json = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: ResizeArray<Json>) : Json = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: ResizeArray<Json>) : Json = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: Json.Cases.Case5) : Json = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: Json.Cases.Case5) : Json = nativeOnly

    /// Unchecked, the value as <c>String</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsString: string = nativeOnly

    /// Unchecked, the value as <c>Number</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsNumber: float = nativeOnly

    /// Unchecked, the value as <c>Bool</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsBool: bool = nativeOnly

    /// Unchecked, the value as <c>JsonArray</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsJsonArray: ResizeArray<Json> = nativeOnly

    /// Unchecked, the value as <c>Case5</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase5: Json.Cases.Case5 = nativeOnly

module Nested =

    [<RequireQualifiedAccess>]
    [<Erase>]
    type Item =
        | Nested of Nested
        | String of string

        [<Emit("$0")>]
        static member op_Implicit(value: Nested) : Item = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: Nested) : Item = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: string) : Item = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: string) : Item = nativeOnly

        /// Unchecked, the value as <c>Nested</c> whatever case it holds
        [<Emit("$0")>]
        member _.AsNested: Nested = nativeOnly

        /// Unchecked, the value as <c>String</c> whatever case it holds
        [<Emit("$0")>]
        member _.AsString: string = nativeOnly

module Tree =

    [<RequireQualifiedAccess>]
    [<Erase>]
    type Item =
        | Tree of Tree
        | Number of float

        [<Emit("$0")>]
        static member op_Implicit(value: Tree) : Item = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: Tree) : Item = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: float) : Item = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: float) : Item = nativeOnly

        /// Unchecked, the value as <c>Tree</c> whatever case it holds
        [<Emit("$0")>]
        member _.AsTree: Tree = nativeOnly

        /// Unchecked, the value as <c>Number</c> whatever case it holds
        [<Emit("$0")>]
        member _.AsNumber: float = nativeOnly

module Json =

    module Cases =

        [<AllowNullLiteral>]
        [<Interface>]
        type Case5 =
            [<EmitIndexer>]
            abstract member Item: key: string -> Json with get, set
            [<Emit("Object.fromEntries($0)")>]
            static member Create (entries: seq<string * Json>) : Case5 = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
