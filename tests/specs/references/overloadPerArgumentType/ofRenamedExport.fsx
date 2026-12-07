module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("check", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member check (actual: Page) : PageAssertions = nativeOnly
    [<Import("check", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member check<'T> (actual: 'T) : ValueAssertions = nativeOnly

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
type ValueAssertions =
    abstract member toBe: expected: obj -> unit

[<AllowNullLiteral>]
[<Interface>]
type Matchers<'T> =
    interface end

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
