module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("f", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member f<'U> (actual: Page, other: 'U) : M.OfPageU_1<'U> = nativeOnly
    [<Import("f", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member f<'T, 'U> (actual: 'T, other: 'U) : M.OfUnknownU_1<'U> = nativeOnly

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
    abstract member expect: actual: Page -> M.OfPageX<'X>
    abstract member expect<'T>: actual: 'T -> M.OfUnknownX<'X>
    abstract member generic<'U>: actual: Page * other: 'U -> M.OfPageU<'U>
    abstract member generic<'T, 'U>: actual: 'T * other: 'U -> M.OfUnknownU<'U>

module M =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPageX<'X> =
        inherit A1<'X>
        abstract member not: M.OfPageX<'X> with get, set
        abstract member value: 'X with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknownX<'X> =
        inherit Generic<'X>
        abstract member not: M.OfUnknownX<'X> with get, set
        abstract member value: 'X with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPageU<'U> =
        inherit A1<'U>
        abstract member not: M.OfPageU<'U> with get, set
        abstract member value: 'U with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknownU<'U> =
        inherit Generic<'U>
        abstract member not: M.OfUnknownU<'U> with get, set
        abstract member value: 'U with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPageU_1<'U> =
        inherit A1<'U>
        abstract member not: M.OfPageU_1<'U> with get, set
        abstract member value: 'U with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknownU_1<'U> =
        inherit Generic<'U>
        abstract member not: M.OfUnknownU_1<'U> with get, set
        abstract member value: 'U with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
