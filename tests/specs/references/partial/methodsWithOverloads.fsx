module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Emitter =
    abstract member on: a: string -> unit
    abstract member on: a: float -> unit
    abstract member union: a: string -> unit
    abstract member union: a: float -> unit
    [<Emit("$0.emit('close',$1...)")>]
    abstract member emit_close: code: float -> bool

[<AllowNullLiteral>]
[<Interface>]
type P =
    abstract member on: P.Partial.On option with get, set
    abstract member union: (U2<string, float> -> unit) option with get, set
    abstract member emit: P.Partial.Emit option with get, set

module P =

    module Partial =

        [<AllowNullLiteral>]
        [<Interface>]
        type On =
            [<Emit("$0($1...)")>]
            abstract member Invoke: a: string -> unit
            [<Emit("$0($1...)")>]
            abstract member Invoke: a: float -> unit

        type Emit =
            delegate of event: string * code: float -> bool

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
