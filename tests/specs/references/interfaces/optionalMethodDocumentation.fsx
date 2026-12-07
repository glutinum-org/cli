module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type A =
    /// <summary>
    /// Listen to the close event
    /// Listen to the data event
    /// </summary>
    abstract member on: A.On option with get, set
    /// <summary>
    /// Get a value
    /// </summary>
    abstract member get: A.Get option with get, set

module A =

    [<AllowNullLiteral>]
    [<Interface>]
    type On =
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string * listener: (unit -> unit) -> unit
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string * listener: (string -> unit) -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type Get =
        [<Emit("$0($1...)")>]
        abstract member Invoke<'T>: key: string -> 'T

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
