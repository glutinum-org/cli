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
type Make<'T, 'Ext> =
    abstract member ext: 'Ext with get, set

[<AllowNullLiteral>]
[<Interface>]
type Expect<'Ext> =
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Page -> Make.OfPage
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Locator -> Make.OfLocator
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: actual: 'T -> Make.OfUnknown

[<AllowNullLiteral>]
[<Interface>]
type Mine =
    abstract member mine: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (mine: string) : Mine = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type MyExpect =
    abstract member extra: string with get, set
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Page -> Make.OfPageMine
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Locator -> Make.OfLocatorMine
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: actual: 'T -> Make.OfUnknownMine

type Indirect<'X> =
    Expect<'X>

[<AllowNullLiteral>]
[<Interface>]
type MyIndirect =
    abstract member extra: string with get, set
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: actual: 'T -> Make<'T, Mine>

type Expect =
    Expect<obj>

module Make =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        abstract member ext: obj with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfLocator =
        inherit LocatorAssertions
        abstract member ext: obj with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit GenericAssertions
        abstract member ext: obj with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPageMine =
        inherit PageAssertions
        abstract member ext: Mine with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfLocatorMine =
        inherit LocatorAssertions
        abstract member ext: Mine with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknownMine =
        inherit GenericAssertions
        abstract member ext: Mine with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
