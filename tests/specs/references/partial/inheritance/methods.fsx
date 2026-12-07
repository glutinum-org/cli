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
    abstract member on: Draft.Page.On option with get, set
    abstract member gen: Draft.Page.Gen option with get, set

module Draft =

    module Page =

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
