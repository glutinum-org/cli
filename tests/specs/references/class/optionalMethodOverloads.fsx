module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("C", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member C () : C = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("C", "REPLACE_ME_WITH_MODULE_NAME")>]
type C =
    abstract member on: (string -> unit) option with get, set
    abstract member union: (U2<string, float> -> unit) option with get, set
    abstract member gen: (obj -> obj) option with get, set
    abstract member run: unit -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
