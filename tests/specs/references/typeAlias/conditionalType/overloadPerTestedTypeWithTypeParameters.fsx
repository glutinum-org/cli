module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("f", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member f<'U> (actual: Page, other: 'U) : Exports.F.MOfPage<'U> = nativeOnly
    [<Import("f", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member f<'T, 'U> (actual: 'T, other: 'U) : Exports.F.MOfUnknown<'U> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member a: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (a: string) : Page = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type A1<'R> =
    abstract member toA: unit -> 'R

[<AllowNullLiteral>]
[<Interface>]
type Generic<'R> =
    abstract member toBe: unit -> 'R

[<AllowNullLiteral>]
[<Interface>]
type M<'T, 'R> =
    abstract member not: M<'T, 'R> with get, set
    abstract member value: 'R with get, set

[<AllowNullLiteral>]
[<Interface>]
type E<'X> =
    abstract member expect: actual: Page -> E.Expect.MOfPage<'X>
    abstract member expect<'T>: actual: 'T -> E.Expect.MOfUnknown<'X>
    abstract member generic<'U>: actual: Page * other: 'U -> E.Generic.MOfPage<'U>
    abstract member generic<'T, 'U>: actual: 'T * other: 'U -> E.Generic.MOfUnknown<'U>

module E =

    module Expect =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage<'X> =
            inherit A1<'X>
            abstract member not: E.Expect.MOfPage<'X> with get, set
            abstract member value: 'X with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfUnknown<'X> =
            inherit Generic<'X>
            abstract member not: E.Expect.MOfUnknown<'X> with get, set
            abstract member value: 'X with get, set

    module Generic =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage<'U> =
            inherit A1<'U>
            abstract member not: E.Generic.MOfPage<'U> with get, set
            abstract member value: 'U with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfUnknown<'U> =
            inherit Generic<'U>
            abstract member not: E.Generic.MOfUnknown<'U> with get, set
            abstract member value: 'U with get, set

module Exports =

    module F =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage<'U> =
            inherit A1<'U>
            abstract member not: Exports.F.MOfPage<'U> with get, set
            abstract member value: 'U with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfUnknown<'U> =
            inherit Generic<'U>
            abstract member not: Exports.F.MOfUnknown<'U> with get, set
            abstract member value: 'U with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
