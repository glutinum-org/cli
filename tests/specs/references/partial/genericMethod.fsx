module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Box =
    abstract member gen<'T>: value: 'T -> 'T

[<AllowNullLiteral>]
[<Interface>]
type P =
    abstract member gen: P.Partial.Gen option with get, set

module P =

    module Partial =

        [<AllowNullLiteral>]
        [<Interface>]
        type Gen =
            [<Emit("$0($1...)")>]
            abstract member Invoke<'T>: value: 'T -> 'T

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
