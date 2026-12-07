module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("all", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline all: assertions_.Exports = nativeOnly

module assertions_ =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Emit("$0.expect($1...)")>]
        abstract member expect: actual: string -> unit
        [<Emit("$0.over($1...)")>]
        abstract member over: value: string -> unit
        [<Emit("$0.over($1...)")>]
        abstract member over: value: float -> string
        [<Emit("$0.version")>]
        abstract member version: float
        [<Emit("$0.retries")>]
        abstract member retries: float
        [<Emit("$0.check($1...)")>]
        abstract member check: actual: string -> unit
        [<Emit("$0.overloaded($1...)")>]
        abstract member overloaded: value: string -> unit
        [<Emit("$0.overloaded($1...)")>]
        abstract member overloaded: value: float -> string
        [<Emit("$0.currentVersion")>]
        abstract member currentVersion: float
        [<Emit("$0.maxRetries")>]
        abstract member maxRetries: float

[<AllowNullLiteral>]
[<Interface>]
type Picked =
    abstract member check: actual: string -> unit
    abstract member overloaded: value: string -> unit
    abstract member overloaded: value: float -> string
    abstract member currentVersion: float with get
    abstract member maxRetries: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type Heritage =
    abstract member extra: string with get, set
    abstract member check: actual: string -> unit
    abstract member currentVersion: float with get

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
