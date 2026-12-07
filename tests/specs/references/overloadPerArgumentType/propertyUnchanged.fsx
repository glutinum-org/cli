module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Checker", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Checker<'Options> () : Checker<'Options> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string

[<AllowNullLiteral>]
[<Interface>]
type Locator =
    abstract member click: unit -> JS.Promise<unit>

[<AllowNullLiteral>]
[<Interface>]
type PageAssertions =
    abstract member toHaveURL: url: string -> JS.Promise<unit>

[<AllowNullLiteral>]
[<Interface>]
type LocatorAssertions =
    abstract member toBeVisible: unit -> JS.Promise<unit>

[<AllowNullLiteral>]
[<Interface>]
type GenericAssertions =
    abstract member toBe: expected: obj -> unit

[<AllowNullLiteral>]
[<Interface>]
type Matchers<'T> =
    interface end

type Check<'Options> =
    delegate of actual: obj * options: 'Options -> obj

[<AllowNullLiteral>]
[<Interface>]
type Checks =
    abstract member check: (obj -> obj) with get
    abstract member withOptions<'T>: actual: 'T * options: string -> obj
    abstract member writable: (obj -> obj) with get, set
    abstract member writableAlias<'T>: actual: 'T * options: float -> obj
    abstract member optional: (obj -> obj) option with get, set
    abstract member register: callback: (obj -> obj) -> unit

[<AllowNullLiteral>]
[<Interface>]
[<Import("Checker", "REPLACE_ME_WITH_MODULE_NAME")>]
type Checker<'Options> =
    abstract member check: (obj -> obj) with get, set
    abstract member withOptions<'T>: actual: 'T * options: 'Options -> obj
    [<Emit("import { Checker } from \"REPLACE_ME_WITH_MODULE_NAME\";\nChecker.create{{=$0}}")>]
    static member inline create
        with get () : (obj -> obj) =
            nativeOnly
        and set (value: (obj -> obj)) =
            nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
