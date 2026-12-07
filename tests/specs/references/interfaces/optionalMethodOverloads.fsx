module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type A =
    abstract member on: A.On option with get, set
    abstract member union: (U2<string, float> -> unit) option with get, set
    abstract member gen: A.Gen option with get, set
    abstract member req: unit -> unit

module A =

    [<AllowNullLiteral>]
    [<Interface>]
    type On =
        [<Emit("$0($1...)")>]
        abstract member Invoke: a: string -> unit
        [<Emit("$0($1...)")>]
        abstract member Invoke: a: float -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type Gen =
        [<Emit("$0($1...)")>]
        abstract member Invoke<'T>: value: 'T -> 'T

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
