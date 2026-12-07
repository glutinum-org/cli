module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string
    abstract member title: string with get, set
    abstract member on: a: string -> unit
    abstract member on: a: float -> unit
    abstract member gen<'T>: value: 'T -> 'T

[<AllowNullLiteral>]
[<Interface>]
type Draft =
    abstract member id: float with get, set
    abstract member url: (unit -> string) option with get, set
    abstract member title: string option with get, set
    abstract member on: (string -> unit) option with get, set
    abstract member gen: (obj -> obj) option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
