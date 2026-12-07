module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Options =
    abstract member title: string with get, set
    abstract member description: string option with get, set
    abstract member retries: float option with get
    abstract member validate: (unit -> bool) option with get, set
    abstract member run: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type RequiredOptions =
    abstract member title: string with get, set
    abstract member description: string with get, set
    abstract member retries: float with get
    abstract member validate: unit -> bool
    abstract member run: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type Holder =
    abstract member options: Holder.Options with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (options: Holder.Options) : Holder = nativeOnly

module Holder =

    [<AllowNullLiteral>]
    [<Interface>]
    type Options =
        abstract member title: string with get, set
        abstract member description: string with get, set
        abstract member retries: float with get
        abstract member validate: unit -> bool
        abstract member run: unit -> unit
        [<ParamObject; Emit("$0")>]
        static member Create (title: string, description: string, retries: float, validate: (unit -> bool), run: (unit -> unit)) : Options = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
