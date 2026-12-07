module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Page", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Page (url: string) : Page = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Page", "REPLACE_ME_WITH_MODULE_NAME")>]
type Page =
    abstract member url: unit -> string
    abstract member title: string with get, set
    [<Emit("import { Page } from \"REPLACE_ME_WITH_MODULE_NAME\";\nPage.create()")>]
    static member inline create () : Page = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type P =
    abstract member url: (unit -> string) option with get, set
    abstract member title: string option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
