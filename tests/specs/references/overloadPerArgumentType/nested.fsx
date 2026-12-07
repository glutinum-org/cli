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
type MakeMatchers<'R, 'T, 'Ext> =
    abstract member not: MakeMatchers<'R, 'T, 'Ext> with get, set
    abstract member resolves: MakeMatchers<JS.Promise<'R>, 'T, 'Ext> with get, set
    abstract member rejects: MakeMatchers<JS.Promise<'R>, obj, 'Ext> with get, set
    abstract member extra: 'Ext with get, set
    abstract member count: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type Expect<'Ext> =
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Page * ?message: string -> MakeMatchers.OfPage
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Locator * ?message: string -> MakeMatchers.OfLocator
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: actual: 'T * ?message: string -> MakeMatchers.OfUnknown
    abstract member soft: actual: Page * ?message: string -> MakeMatchers.OfPage
    abstract member soft: actual: Locator * ?message: string -> MakeMatchers.OfLocator
    abstract member soft<'T>: actual: 'T * ?message: string -> MakeMatchers.OfUnknown
    abstract member poll: actual: Page * ?message: string -> MakeMatchers.OfPromisePage
    abstract member poll: actual: Locator * ?message: string -> MakeMatchers.OfPromiseLocator
    abstract member poll<'T>: actual: 'T * ?message: string -> MakeMatchers.OfPromiseUnknown

[<AllowNullLiteral>]
[<Interface>]
type Other =
    abstract member expect: actual: Page -> MakeMatchers.OfPage
    abstract member expect: actual: Locator -> MakeMatchers.OfLocator
    abstract member expect<'T>: actual: 'T -> MakeMatchers.OfUnknown

type Expect =
    Expect<obj>

module MakeMatchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        abstract member not: MakeMatchers.OfPage with get, set
        abstract member resolves: MakeMatchers.OfPromisePage with get, set
        abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
        abstract member extra: obj with get, set
        abstract member count: float with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromisePage =
        inherit PageAssertions
        abstract member not: MakeMatchers.OfPromisePage with get, set
        abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Page, obj> with get, set
        abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
        abstract member extra: obj with get, set
        abstract member count: float with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfLocator =
        inherit LocatorAssertions
        abstract member not: MakeMatchers.OfLocator with get, set
        abstract member resolves: MakeMatchers.OfPromiseLocator with get, set
        abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
        abstract member extra: obj with get, set
        abstract member count: float with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromiseLocator =
        inherit LocatorAssertions
        abstract member not: MakeMatchers.OfPromiseLocator with get, set
        abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Locator, obj> with get, set
        abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
        abstract member extra: obj with get, set
        abstract member count: float with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit GenericAssertions<unit>
        abstract member not: MakeMatchers.OfUnknown with get, set
        abstract member resolves: MakeMatchers.OfPromiseUnknown with get, set
        abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
        abstract member extra: obj with get, set
        abstract member count: float with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromiseUnknown =
        inherit GenericAssertions<JS.Promise<unit>>
        abstract member not: MakeMatchers.OfPromiseUnknown with get, set
        abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
        abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
        abstract member extra: obj with get, set
        abstract member count: float with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
