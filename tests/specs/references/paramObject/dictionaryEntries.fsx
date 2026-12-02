module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type LineDecorationSpec =
    abstract member attributes: LineDecorationSpec.attributes option with get, set
    abstract member ``class``: string option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (?attributes: LineDecorationSpec.attributes, ?``class``: string) : LineDecorationSpec = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Headers =
    [<EmitIndexer>]
    abstract member Item: name: string -> U2<string, ResizeArray<string>> with get, set
    [<Emit("Object.fromEntries($0)")>]
    static member Create (entries: seq<string * U2<string, ResizeArray<string>>>) : Headers = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Counts =
    [<EmitIndexer>]
    abstract member Item: key: string -> float with get, set
    [<Emit("Object.fromEntries($0)")>]
    static member Create (entries: seq<string * float>) : Counts = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Mixed =
    [<EmitIndexer>]
    abstract member Item: key: string -> float with get, set
    abstract member total: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (total: float) : Mixed = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type StringMap =
    [<EmitIndexer>]
    abstract member Item: name: string -> string option with get, set
    [<Emit("Object.fromEntries($0)")>]
    static member Create (entries: seq<string * string>) : StringMap = nativeOnly

module LineDecorationSpec =

    [<AllowNullLiteral>]
    [<Interface>]
    type attributes =
        [<EmitIndexer>]
        abstract member Item: key: string -> string with get, set
        [<Emit("Object.fromEntries($0)")>]
        static member Create (entries: seq<string * string>) : attributes = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
