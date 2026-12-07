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
type Common<'R, 'Ext> =
    abstract member toBe: expected: obj -> 'R
    abstract member self: MakeMatchers<'R, Page, 'Ext> with get, set
    abstract member extra: 'Ext with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (toBe: (obj -> 'R), self: MakeMatchers<'R, Page, 'Ext>, extra: 'Ext) : Common<'R, 'Ext> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Marker =
    abstract member marker: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (marker: string) : Marker = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type SpecificMatchers<'R, 'T, 'Ext> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type MakeMatchers<'R, 'T, 'Ext> =
    abstract member not: MakeMatchers<'R, 'T, 'Ext> with get, set
    abstract member resolves: MakeMatchers<JS.Promise<'R>, 'T, 'Ext> with get, set
    abstract member toBe: expected: obj -> 'R
    abstract member self: MakeMatchers<'R, Page, 'Ext> with get, set
    abstract member extra: 'Ext with get, set

[<AllowNullLiteral>]
[<Interface>]
type Expect<'Ext> =
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Page -> MakeMatchers.OfPage
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Locator -> MakeMatchers.OfLocator
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: actual: 'T -> MakeMatchers.OfUnknown

type Expect =
    Expect<obj>

module MakeMatchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        inherit Common.OfVoid
        abstract member not: MakeMatchers.OfPage with get, set
        abstract member resolves: MakeMatchers.OfPromisePage with get, set
        abstract member marker: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromisePage =
        inherit PageAssertions
        inherit Common.OfPromise
        abstract member not: MakeMatchers.OfPromisePage with get, set
        abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Page, obj> with get, set
        abstract member marker: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfLocator =
        inherit LocatorAssertions
        inherit Common.OfVoid
        abstract member not: MakeMatchers.OfLocator with get, set
        abstract member resolves: MakeMatchers.OfPromiseLocator with get, set
        abstract member marker: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromiseLocator =
        inherit LocatorAssertions
        inherit Common.OfPromise
        abstract member not: MakeMatchers.OfPromiseLocator with get, set
        abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Locator, obj> with get, set
        abstract member marker: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit Common.OfVoid
        abstract member not: MakeMatchers.OfUnknown with get, set
        abstract member resolves: MakeMatchers.OfPromiseUnknown with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromiseUnknown =
        inherit Common.OfPromise
        abstract member not: MakeMatchers.OfPromiseUnknown with get, set
        abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set

module Common =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPromise =
        abstract member toBe: expected: obj -> JS.Promise<unit>
        abstract member self: MakeMatchers.OfPromisePage with get, set
        abstract member extra: obj with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfVoid =
        abstract member toBe: expected: obj -> unit
        abstract member self: MakeMatchers.OfPage with get, set
        abstract member extra: obj with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
