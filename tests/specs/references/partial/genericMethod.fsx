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
    abstract member gen: (obj -> obj) option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
