module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("handle", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member handle (request: Request) : unit = nativeOnly
    [<Import("Request", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Request () : Request = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Request", "REPLACE_ME_WITH_MODULE_NAME")>]
type Request =
    abstract member url: string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
