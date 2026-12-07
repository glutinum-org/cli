module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Page) : MakeMatchers.OfPage = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Locator) : MakeMatchers.OfLocator = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : MakeMatchers.OfUnknown = nativeOnly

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
type GenericAssertions<'R> =
    /// <summary>
    /// Compares with <c>Object.is</c>.
    /// </summary>
    abstract member toBe: expected: obj -> 'R
    /// <summary>
    /// Ensures the value is not <c>undefined</c>.
    /// </summary>
    abstract member toBeDefined: unit -> 'R
    abstract member toEqual: expected: obj -> 'R

[<AllowNullLiteral>]
[<Interface>]
type Matchers<'R, 'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type AllowedGenericMatchers<'R, 'T> =
    /// <summary>
    /// Compares with <c>Object.is</c>.
    /// </summary>
    abstract member toBe: expected: obj -> 'R
    /// <summary>
    /// Ensures the value is not <c>undefined</c>.
    /// </summary>
    abstract member toBeDefined: unit -> 'R

[<AllowNullLiteral>]
[<Interface>]
type SpecificMatchers<'R, 'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type MakeMatchers<'R, 'T> =
    interface end

module MakeMatchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        inherit MakeMatchers.PickOfGenericAssertions
        abstract member not: MakeMatchers.OfPage with get, set
        abstract member resolves: MakeMatchers.OfPromisePage with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromisePage =
        inherit PageAssertions
        inherit MakeMatchers.PickOfGenericAssertionsPromise
        abstract member not: MakeMatchers.OfPromisePage with get, set
        abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Page> with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type PickOfGenericAssertionsPromise =
        /// <summary>
        /// Compares with <c>Object.is</c>.
        /// </summary>
        abstract member toBe: expected: obj -> JS.Promise<unit>
        /// <summary>
        /// Ensures the value is not <c>undefined</c>.
        /// </summary>
        abstract member toBeDefined: unit -> JS.Promise<unit>

    [<AllowNullLiteral>]
    [<Interface>]
    type PickOfGenericAssertions =
        /// <summary>
        /// Compares with <c>Object.is</c>.
        /// </summary>
        abstract member toBe: expected: obj -> unit
        /// <summary>
        /// Ensures the value is not <c>undefined</c>.
        /// </summary>
        abstract member toBeDefined: unit -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type OfLocator =
        inherit LocatorAssertions
        inherit MakeMatchers.PickOfGenericAssertions
        abstract member not: MakeMatchers.OfLocator with get, set
        abstract member resolves: MakeMatchers.OfPromiseLocator with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromiseLocator =
        inherit LocatorAssertions
        inherit MakeMatchers.PickOfGenericAssertionsPromise
        abstract member not: MakeMatchers.OfPromiseLocator with get, set
        abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Locator> with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit GenericAssertions<unit>
        abstract member not: MakeMatchers.OfUnknown with get, set
        abstract member resolves: MakeMatchers.OfPromiseUnknown with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromiseUnknown =
        inherit GenericAssertions<JS.Promise<unit>>
        abstract member not: MakeMatchers.OfPromiseUnknown with get, set
        abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj> with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
