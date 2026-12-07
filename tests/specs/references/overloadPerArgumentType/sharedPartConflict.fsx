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
    abstract member toBe: expected: string -> JS.Promise<unit>

[<AllowNullLiteral>]
[<Interface>]
type GenericAssertions<'R> =
    abstract member toBe: expected: obj -> 'R
    abstract member toBeDefined: unit -> 'R

[<AllowNullLiteral>]
[<Interface>]
type Named<'R> =
    abstract member name: 'R with get, set
    abstract member toBeDefined: unit -> 'R
    [<ParamObject; Emit("$0")>]
    static member Create (name: 'R, toBeDefined: (unit -> 'R)) : Named<'R> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type SpecificMatchers<'R, 'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type MakeMatchers<'R, 'T> =
    abstract member not: MakeMatchers<'R, 'T> with get, set

module MakeMatchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        abstract member not: MakeMatchers.OfPage with get, set
        abstract member toBe: expected: obj -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type OfLocator =
        abstract member not: MakeMatchers.OfLocator with get, set
        abstract member name: obj with get, set
        abstract member toBeDefined: unit -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit GenericAssertions<unit>
        abstract member not: MakeMatchers.OfUnknown with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
