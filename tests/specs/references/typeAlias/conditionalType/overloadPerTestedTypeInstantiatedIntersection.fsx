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
    abstract member Invoke: actual: Page -> Expect.Invoke.MakeOfPage
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Locator -> Expect.Invoke.MakeOfLocator
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: actual: 'T -> Expect.Invoke.MakeOfUnknown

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
    abstract member Invoke: actual: Page -> MyExpect.Invoke.MakeOfPage
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Locator -> MyExpect.Invoke.MakeOfLocator
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: actual: 'T -> MyExpect.Invoke.MakeOfUnknown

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

module Expect =

    module Invoke =

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeOfPage =
            inherit PageAssertions
            abstract member ext: obj with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeOfLocator =
            inherit LocatorAssertions
            abstract member ext: obj with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeOfUnknown =
            inherit GenericAssertions
            abstract member ext: obj with get, set

module MyExpect =

    module Invoke =

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeOfPage =
            inherit PageAssertions
            abstract member ext: Mine with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeOfLocator =
            inherit LocatorAssertions
            abstract member ext: Mine with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeOfUnknown =
            inherit GenericAssertions
            abstract member ext: Mine with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
