module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("a", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member a (actual: Page) : Exports.A.MOfPage = nativeOnly
    [<Import("a", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member a (actual: page) : Exports.A.MOfPage_1 = nativeOnly
    [<Import("a", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member a (actual: U2<string, float>) : Exports.A.MOfUnknown = nativeOnly
    [<Import("b", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member b (actual: Page) : Exports.B.MOfPage = nativeOnly
    [<Import("b", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member b (actual: page) : Exports.B.MOfPage_1 = nativeOnly
    [<Import("b", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member b<'T> (actual: 'T) : Exports.B.MOfUnknown = nativeOnly
    [<Import("c", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member c (actual: Page) : Exports.C.MOfPage = nativeOnly
    [<Import("c", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member c (actual: page) : Exports.C.MOfPage_1 = nativeOnly
    [<Import("c", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member c<'T> (actual: 'T) : Exports.C.MOfArray = nativeOnly
    [<Import("d", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member d (actual: Page) : Exports.D.MOfPage = nativeOnly
    [<Import("d", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member d (actual: page) : Exports.D.MOfPage_1 = nativeOnly
    [<Import("d", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member d<'T> (actual: 'T) : Exports.D.MOfRecord = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string

[<AllowNullLiteral>]
[<Interface>]
type page =
    abstract member url2: unit -> string

[<AllowNullLiteral>]
[<Interface>]
type PageAssertions =
    abstract member toHaveURL: url: string -> JS.Promise<unit>

[<AllowNullLiteral>]
[<Interface>]
type GenericAssertions =
    abstract member toBe: expected: obj -> unit

[<AllowNullLiteral>]
[<Interface>]
type M<'T> =
    abstract member not: M<'T> with get, set

module Exports =

    module A =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage =
            inherit PageAssertions
            abstract member not: Exports.A.MOfPage with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage_1 =
            inherit PageAssertions
            abstract member not: Exports.A.MOfPage_1 with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfUnknown =
            inherit GenericAssertions
            abstract member not: Exports.A.MOfUnknown with get, set

    module B =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage =
            inherit PageAssertions
            abstract member not: Exports.B.MOfPage with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage_1 =
            inherit PageAssertions
            abstract member not: Exports.B.MOfPage_1 with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfUnknown =
            inherit GenericAssertions
            abstract member not: Exports.B.MOfUnknown with get, set

    module C =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage =
            inherit PageAssertions
            abstract member not: Exports.C.MOfPage with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage_1 =
            inherit PageAssertions
            abstract member not: Exports.C.MOfPage_1 with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfArray =
            inherit GenericAssertions
            abstract member not: Exports.C.MOfArray with get, set

    module D =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage =
            inherit PageAssertions
            abstract member not: Exports.D.MOfPage with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage_1 =
            inherit PageAssertions
            abstract member not: Exports.D.MOfPage_1 with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfRecord =
            inherit GenericAssertions
            abstract member not: Exports.D.MOfRecord with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
