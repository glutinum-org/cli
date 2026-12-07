module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Page) : PageAssertions = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Locator) : LocatorAssertions = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : GenericAssertions = nativeOnly
    [<Import("check", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member check (actual: Page, ?message: string) : PageAssertions = nativeOnly
    [<Import("check", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member check (actual: Locator, ?message: string) : LocatorAssertions = nativeOnly
    [<Import("check", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member check<'T> (actual: 'T, ?message: string) : GenericAssertions = nativeOnly
    [<Import("again", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member again (actual: Page) : PageAssertions = nativeOnly
    [<Import("again", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member again (actual: Locator) : LocatorAssertions = nativeOnly
    [<Import("again", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member again<'T> (actual: 'T) : GenericAssertions = nativeOnly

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

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
