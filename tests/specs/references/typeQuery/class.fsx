module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("DayJs", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member DayJs () : DayJs = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("DayJs", "REPLACE_ME_WITH_MODULE_NAME")>]
type DayJs =
    interface end

type PluginFunc =
    DayJs.Constructor -> unit

module DayJs =

    [<AllowNullLiteral>]
    [<Interface>]
    type Constructor =
        [<EmitConstructor>]
        abstract member Create: unit -> DayJs

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
