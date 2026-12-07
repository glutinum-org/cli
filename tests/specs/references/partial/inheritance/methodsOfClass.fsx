module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Page", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Page () : Page = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Page", "REPLACE_ME_WITH_MODULE_NAME")>]
type Page =
    abstract member url: unit -> string
    abstract member title: string with get, set

[<AllowNullLiteral>]
[<Interface>]
type Draft =
    abstract member id: float with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
