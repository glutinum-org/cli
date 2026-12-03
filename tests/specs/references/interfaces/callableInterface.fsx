module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

/// <summary>
/// Called for each event
/// </summary>
type EventListener =
    Event -> unit

[<AllowNullLiteral>]
[<Interface>]
type Mapper<'T> =
    [<Emit("$0($1...)")>]
    abstract member Invoke<'U>: value: 'T * index: float -> 'U

[<AllowNullLiteral>]
[<Interface>]
type Overloaded =
    [<Emit("$0($1...)")>]
    abstract member Invoke: value: string -> float
    [<Emit("$0($1...)")>]
    abstract member Invoke: unit -> float

[<AllowNullLiteral>]
[<Interface>]
type WithProperty =
    [<Emit("$0($1...)")>]
    abstract member Invoke: value: string -> float
    abstract member displayName: string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
