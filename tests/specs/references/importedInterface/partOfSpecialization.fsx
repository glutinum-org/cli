module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Page) : Matchers.OfPage = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Locator) : Matchers.OfLocator = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : Matchers.OfUnknown = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Matchers<'T> =
    abstract member not: Matchers<'T> with get, set
    abstract member toBe: expected: obj -> unit

module Matchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        inherit GenericAssertions<unit>
        abstract member not: Matchers.OfPage with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfLocator =
        inherit Locator
        inherit GenericAssertions<unit>
        abstract member not: Matchers.OfLocator with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit GenericAssertions<unit>
        abstract member not: Matchers.OfUnknown with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
