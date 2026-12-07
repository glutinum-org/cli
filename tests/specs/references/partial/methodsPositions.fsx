module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("patch", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member patch (page: Exports.Patch.Page) : Exports.Patch = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string
    abstract member title: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (url: (unit -> string), title: string) : Page = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Nested =
    abstract member url: (unit -> string) option with get, set
    abstract member title: string option with get, set

[<AllowNullLiteral>]
[<Interface>]
type Holder =
    abstract member page: Holder.Page with get, set
    abstract member update: page: Holder.Update.Page -> Holder.Update
    [<ParamObject; Emit("$0")>]
    static member Create (page: Holder.Page, update: (Holder.Update.Page -> Holder.Update)) : Holder = nativeOnly

module Holder =

    [<AllowNullLiteral>]
    [<Interface>]
    type Page =
        abstract member url: (unit -> string) option with get, set
        abstract member title: string option with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Update =
        abstract member url: (unit -> string) option with get, set
        abstract member title: string option with get, set

    module Update =

        [<AllowNullLiteral>]
        [<Interface>]
        type Page =
            abstract member url: (unit -> string) option with get, set
            abstract member title: string option with get, set

module Exports =

    [<AllowNullLiteral>]
    [<Interface>]
    type Patch =
        abstract member url: (unit -> string) option with get, set
        abstract member title: string option with get, set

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
