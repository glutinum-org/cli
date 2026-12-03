module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("one", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member one (x: float) : string = nativeOnly
    [<Import("two", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member two (x: float, ?y: string) : unit = nativeOnly
    [<Import("gen", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member gen<'T> (x: 'T) : 'T = nativeOnly
    [<Import("marked", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member marked<'P> (src: string) : 'P = nativeOnly
    [<Import("marked", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member marked (src: string) : string = nativeOnly
    [<Import("marked", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member marked (src: string, enabled: bool) : string = nativeOnly
    [<Import("parse", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member parse<'P> (src: string) : 'P = nativeOnly
    [<Import("parse", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member parse (src: string) : string = nativeOnly
    [<Import("parse", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member parse (src: string, enabled: bool) : string = nativeOnly
    [<Import("options", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member options (value: string) : obj = nativeOnly
    [<Import("handler", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline handler: Handler = nativeOnly
    [<Import("formatters", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline formatters: Exports.formatters__.Type = nativeOnly

type Handler =
    float -> unit

module Exports =

    module formatters__ =

        [<AllowNullLiteral>]
        [<Interface>]
        type Type =
            abstract member a: (float -> string) with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (a: (float -> string)) : Type = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
