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
    abstract member Invoke: actual: Page * ?message: string -> Expect.Invoke.MakeMatchersOfPage
    [<Emit("$0($1...)")>]
    abstract member Invoke: actual: Locator * ?message: string -> Expect.Invoke.MakeMatchersOfLocator
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: actual: 'T * ?message: string -> Expect.Invoke.MakeMatchersOfUnknown
    abstract member soft: actual: Page * ?message: string -> Expect.Soft.MakeMatchersOfPage
    abstract member soft: actual: Locator * ?message: string -> Expect.Soft.MakeMatchersOfLocator
    abstract member soft<'T>: actual: 'T * ?message: string -> Expect.Soft.MakeMatchersOfUnknown
    abstract member poll: actual: Page * ?message: string -> Expect.Poll.MakeMatchersOfPage
    abstract member poll: actual: Locator * ?message: string -> Expect.Poll.MakeMatchersOfLocator
    abstract member poll<'T>: actual: 'T * ?message: string -> Expect.Poll.MakeMatchersOfUnknown

[<AllowNullLiteral>]
[<Interface>]
type Other =
    abstract member expect: actual: Page -> Other.Expect.MakeMatchersOfPage
    abstract member expect: actual: Locator -> Other.Expect.MakeMatchersOfLocator
    abstract member expect<'T>: actual: 'T -> Other.Expect.MakeMatchersOfUnknown

type Expect =
    Expect<obj>

module Expect =

    module Invoke =

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfPage =
            inherit PageAssertions
            abstract member not: Expect.Invoke.MakeMatchersOfPage with get, set
            abstract member resolves: Expect.Invoke.MakeMatchersOfPage.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfPage =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit PageAssertions
                abstract member not: Expect.Invoke.MakeMatchersOfPage.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Page, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfLocator =
            inherit LocatorAssertions
            abstract member not: Expect.Invoke.MakeMatchersOfLocator with get, set
            abstract member resolves: Expect.Invoke.MakeMatchersOfLocator.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfLocator =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit LocatorAssertions
                abstract member not: Expect.Invoke.MakeMatchersOfLocator.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Locator, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfUnknown =
            inherit GenericAssertions<unit>
            abstract member not: Expect.Invoke.MakeMatchersOfUnknown with get, set
            abstract member resolves: Expect.Invoke.MakeMatchersOfUnknown.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfUnknown =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit GenericAssertions<JS.Promise<unit>>
                abstract member not: Expect.Invoke.MakeMatchersOfUnknown.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

    module Soft =

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfPage =
            inherit PageAssertions
            abstract member not: Expect.Soft.MakeMatchersOfPage with get, set
            abstract member resolves: Expect.Soft.MakeMatchersOfPage.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfPage =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit PageAssertions
                abstract member not: Expect.Soft.MakeMatchersOfPage.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Page, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfLocator =
            inherit LocatorAssertions
            abstract member not: Expect.Soft.MakeMatchersOfLocator with get, set
            abstract member resolves: Expect.Soft.MakeMatchersOfLocator.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfLocator =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit LocatorAssertions
                abstract member not: Expect.Soft.MakeMatchersOfLocator.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Locator, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfUnknown =
            inherit GenericAssertions<unit>
            abstract member not: Expect.Soft.MakeMatchersOfUnknown with get, set
            abstract member resolves: Expect.Soft.MakeMatchersOfUnknown.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfUnknown =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit GenericAssertions<JS.Promise<unit>>
                abstract member not: Expect.Soft.MakeMatchersOfUnknown.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

    module Poll =

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfPage =
            inherit PageAssertions
            abstract member not: Expect.Poll.MakeMatchersOfPage with get, set
            abstract member resolves: Expect.Poll.MakeMatchersOfPage.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfPage =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit PageAssertions
                abstract member not: Expect.Poll.MakeMatchersOfPage.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<JS.Promise<unit>>>, Page, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<JS.Promise<unit>>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfLocator =
            inherit LocatorAssertions
            abstract member not: Expect.Poll.MakeMatchersOfLocator with get, set
            abstract member resolves: Expect.Poll.MakeMatchersOfLocator.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfLocator =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit LocatorAssertions
                abstract member not: Expect.Poll.MakeMatchersOfLocator.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<JS.Promise<unit>>>, Locator, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<JS.Promise<unit>>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfUnknown =
            inherit GenericAssertions<JS.Promise<unit>>
            abstract member not: Expect.Poll.MakeMatchersOfUnknown with get, set
            abstract member resolves: Expect.Poll.MakeMatchersOfUnknown.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfUnknown =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit GenericAssertions<JS.Promise<JS.Promise<unit>>>
                abstract member not: Expect.Poll.MakeMatchersOfUnknown.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<JS.Promise<unit>>>, obj, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<JS.Promise<unit>>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

module Other =

    module Expect =

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfPage =
            inherit PageAssertions
            abstract member not: Other.Expect.MakeMatchersOfPage with get, set
            abstract member resolves: Other.Expect.MakeMatchersOfPage.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfPage =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit PageAssertions
                abstract member not: Other.Expect.MakeMatchersOfPage.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Page, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfLocator =
            inherit LocatorAssertions
            abstract member not: Other.Expect.MakeMatchersOfLocator with get, set
            abstract member resolves: Other.Expect.MakeMatchersOfLocator.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfLocator =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit LocatorAssertions
                abstract member not: Other.Expect.MakeMatchersOfLocator.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, Locator, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MakeMatchersOfUnknown =
            inherit GenericAssertions<unit>
            abstract member not: Other.Expect.MakeMatchersOfUnknown with get, set
            abstract member resolves: Other.Expect.MakeMatchersOfUnknown.Resolves with get, set
            abstract member rejects: MakeMatchers<JS.Promise<unit>, obj, obj> with get, set
            abstract member extra: obj with get, set
            abstract member count: float with get, set

        module MakeMatchersOfUnknown =

            [<AllowNullLiteral>]
            [<Interface>]
            type Resolves =
                inherit GenericAssertions<JS.Promise<unit>>
                abstract member not: Other.Expect.MakeMatchersOfUnknown.Resolves with get, set
                abstract member resolves: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member rejects: MakeMatchers<JS.Promise<JS.Promise<unit>>, obj, obj> with get, set
                abstract member extra: obj with get, set
                abstract member count: float with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
