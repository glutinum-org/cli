module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline expect: Expect = nativeOnly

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
    abstract member toBe: expected: obj -> 'R

[<AllowNullLiteral>]
[<Interface>]
type SpecificMatchers<'R, 'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type AllMatchers<'R, 'T> =
    abstract member toHaveURL: url: string -> JS.Promise<unit>
    abstract member toBeVisible: unit -> JS.Promise<unit>
    abstract member toBe: expected: obj -> 'R

[<AllowNullLiteral>]
[<Interface>]
type IfAny<'T, 'Y, 'N> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type MakeMatchers<'R, 'T> =
    abstract member not: MakeMatchers<'R, 'T> with get, set

[<AllowNullLiteral>]
[<Interface>]
type Expect =
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Page * ?message: string -> MakeMatchers.OfPage
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Locator * ?message: string -> MakeMatchers.OfLocator
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: actual: 'T * ?message: string -> MakeMatchers.OfUnknown

module MakeMatchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        abstract member not: MakeMatchers.OfPage with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfLocator =
        inherit LocatorAssertions
        abstract member not: MakeMatchers.OfLocator with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit GenericAssertions<unit>
        abstract member not: MakeMatchers.OfUnknown with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
