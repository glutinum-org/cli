module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Locator", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Locator () : Locator = nativeOnly
    [<Import("TimeoutError", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member TimeoutError () : TimeoutError = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string

[<AllowNullLiteral>]
[<Interface>]
type PageAssertions =
    abstract member toHaveURL: url: string -> unit

[<AllowNullLiteral>]
[<Interface>]
type GenericAssertions<'R> =
    abstract member toBe: expected: obj -> 'R

[<AllowNullLiteral>]
[<Interface>]
type Overloaded =
    [<Emit("$0.on('open')")>]
    abstract member on_open: unit -> unit
    [<Emit("$0.on('close')")>]
    abstract member on_close: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type Other =
    abstract member other: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (other: string) : Other = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Locator", "REPLACE_ME_WITH_MODULE_NAME")>]
type Locator =
    abstract member click: unit -> unit

[<AllowNullLiteral>]
[<AbstractClass>]
[<Import("TimeoutError", "REPLACE_ME_WITH_MODULE_NAME")>]
type TimeoutError =
    inherit Exception
    abstract member timeout: float with get, set

type Callback =
    string -> unit

[<AllowNullLiteral>]
[<Interface>]
type Options =
    abstract member tag: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (tag: string) : Options = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
