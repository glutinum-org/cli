module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("a", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member a (actual: Page) : M.OfPage = nativeOnly
    [<Import("a", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member a (actual: page) : M.OfPage_1 = nativeOnly
    [<Import("a", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member a (actual: U2<string, float>) : M.OfUnion = nativeOnly
    [<Import("b", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member b (actual: Page) : M.OfPage = nativeOnly
    [<Import("b", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member b (actual: page) : M.OfPage_1 = nativeOnly
    [<Import("b", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member b<'T> (actual: 'T) : M.OfObject = nativeOnly
    [<Import("c", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member c (actual: Page) : M.OfPage = nativeOnly
    [<Import("c", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member c (actual: page) : M.OfPage_1 = nativeOnly
    [<Import("c", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member c<'T> (actual: 'T) : M.OfArrayPage = nativeOnly
    [<Import("d", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member d (actual: Page) : M.OfPage = nativeOnly
    [<Import("d", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member d (actual: page) : M.OfPage_1 = nativeOnly
    [<Import("d", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member d<'T> (actual: 'T) : M.OfRecordStringPage = nativeOnly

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

module M =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        abstract member not: M.OfPage with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage_1 =
        inherit PageAssertions
        abstract member not: M.OfPage_1 with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnion =
        inherit GenericAssertions
        abstract member not: M.OfUnion with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfObject =
        inherit GenericAssertions
        abstract member not: M.OfObject with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfArrayPage =
        inherit GenericAssertions
        abstract member not: M.OfArrayPage with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfRecordStringPage =
        inherit GenericAssertions
        abstract member not: M.OfRecordStringPage with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
