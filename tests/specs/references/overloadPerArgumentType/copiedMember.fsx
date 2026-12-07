module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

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

[<AllowNullLiteral>]
[<Interface>]
type Expect =
    abstract member check: actual: Page -> PageAssertions
    abstract member check: actual: Locator -> LocatorAssertions
    abstract member check<'T>: actual: 'T -> GenericAssertions
    abstract member name: string with get, set

[<AllowNullLiteral>]
[<Interface>]
type Extended =
    abstract member check: actual: Page -> PageAssertions
    abstract member check: actual: Locator -> LocatorAssertions
    abstract member check<'T>: actual: 'T -> GenericAssertions
    abstract member name: string with get, set
    abstract member extra: string with get, set

[<AllowNullLiteral>]
[<Interface>]
type Picked =
    abstract member check: actual: Page -> PageAssertions
    abstract member check: actual: Locator -> LocatorAssertions
    abstract member check<'T>: actual: 'T -> GenericAssertions

[<AllowNullLiteral>]
[<Interface>]
type Omitted =
    abstract member check: actual: Page -> PageAssertions
    abstract member check: actual: Locator -> LocatorAssertions
    abstract member check<'T>: actual: 'T -> GenericAssertions

module statics_ =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Emit("$0.expect($1...)")>]
        abstract member expect: actual: Page -> PageAssertions
        [<Emit("$0.expect($1...)")>]
        abstract member expect: actual: Locator -> LocatorAssertions
        [<Emit("$0.expect($1...)")>]
        abstract member expect<'T>: actual: 'T -> GenericAssertions

type StaticType =
    statics_.Exports

[<AllowNullLiteral>]
[<Interface>]
type Api =
    abstract member expect: actual: Page -> PageAssertions
    abstract member expect: actual: Locator -> LocatorAssertions
    abstract member expect<'T>: actual: 'T -> GenericAssertions
    abstract member other: string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
