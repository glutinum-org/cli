module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Module =
    abstract member ``type``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: string) : Module = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Formatter =
    abstract member add: name: string * fc: Formatter_.Add.Fc -> unit

[<AllowNullLiteral>]
[<Interface>]
type FormatterModule =
    inherit Module
    inherit Formatter
    abstract member ``type``: string with get, set

module Formatter_ =

    module Add =

        type Fc =
            delegate of value: obj * lng: string option * options: obj -> string

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
