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
    static member expect<'T> (actual: 'T) : Matchers.OfUnknown = nativeOnly
    [<Import("expectSoft", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectSoft (actual: Page) : SoftMatchers.OfPage = nativeOnly
    [<Import("expectSoft", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectSoft<'T> (actual: 'T) : SoftMatchers.OfUnknown = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string

[<AllowNullLiteral>]
[<Interface>]
type PageAssertions =
    abstract member toHaveURL: url: string -> JS.Promise<unit>

[<AllowNullLiteral>]
[<Interface>]
type GenericAssertions<'R> =
    abstract member toBe: expected: obj -> 'R
    abstract member toBeDefined: unit -> 'R
    abstract member toEqual: expected: obj -> 'R

[<AllowNullLiteral>]
[<Interface>]
type Matchers<'R, 'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type SoftMatchers<'R, 'T> =
    interface end

module Matchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        inherit GenericAssertions.Pick
        abstract member not: Matchers.OfPage with get, set
        abstract member resolves: Matchers.OfPromisePage with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromisePage =
        inherit PageAssertions
        inherit GenericAssertions.PickOfPromise
        abstract member not: Matchers.OfPromisePage with get, set
        abstract member resolves: Matchers<JS.Promise<JS.Promise<unit>>, Page> with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit GenericAssertions<unit>
        abstract member not: Matchers.OfUnknown with get, set
        abstract member resolves: Matchers.OfPromiseUnknown with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromiseUnknown =
        inherit GenericAssertions<JS.Promise<unit>>
        abstract member not: Matchers.OfPromiseUnknown with get, set
        abstract member resolves: Matchers<JS.Promise<JS.Promise<unit>>, obj> with get, set

module GenericAssertions =

    [<AllowNullLiteral>]
    [<Interface>]
    type PickOfPromise =
        abstract member toBe: expected: obj -> JS.Promise<unit>
        abstract member toBeDefined: unit -> JS.Promise<unit>

    [<AllowNullLiteral>]
    [<Interface>]
    type Pick =
        abstract member toBe: expected: obj -> unit
        abstract member toBeDefined: unit -> unit

module SoftMatchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        inherit GenericAssertions.Pick
        inherit Page.Partial
        abstract member soft: bool with get, set
        abstract member tag: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit GenericAssertions<unit>
        abstract member soft: bool with get, set

module Page =

    [<AllowNullLiteral>]
    [<Interface>]
    type Partial =
        abstract member url: (unit -> string) option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
