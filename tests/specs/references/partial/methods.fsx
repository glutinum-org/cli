module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string
    abstract member title: string with get, set
    abstract member callback: (float -> unit) with get, set
    abstract member id: float with get
    abstract member already: (unit -> unit) option with get, set

[<AllowNullLiteral>]
[<Interface>]
type P =
    abstract member url: (unit -> string) option with get, set
    abstract member title: string option with get, set
    abstract member callback: (float -> unit) option with get, set
    abstract member id: float option with get
    abstract member already: (unit -> unit) option with get, set

[<AllowNullLiteral>]
[<Interface>]
type ReadonlyPartial =
    abstract member url: (unit -> string) option with get, set
    abstract member title: string option with get
    abstract member callback: (float -> unit) option with get
    abstract member id: float option with get
    abstract member already: (unit -> unit) option with get

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
