module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type A =
    abstract member on: (string -> unit) option with get, set
    abstract member union: (U2<string, float> -> unit) option with get, set
    abstract member gen: (obj -> obj) option with get, set
    abstract member req: unit -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
