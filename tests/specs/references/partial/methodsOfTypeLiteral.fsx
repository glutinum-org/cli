module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("patch", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member patch (page: Exports.Patch.Page) : unit = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type P =
    abstract member url: (unit -> string) option with get, set
    abstract member title: string option with get, set

module Exports =

    module Patch =

        [<AllowNullLiteral>]
        [<Interface>]
        type Page =
            abstract member url: (unit -> string) option with get, set
            abstract member title: string option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
