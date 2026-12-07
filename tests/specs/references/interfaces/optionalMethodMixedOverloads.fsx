module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type A =
    abstract member on: a: string -> unit
    abstract member on: a: float -> unit
    abstract member off: a: string -> unit
    abstract member off: a: float -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
