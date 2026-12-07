module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: A_.Page) : M.OfPage = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: B_.Page) : M.OfPage_1 = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : M.OfUnknown = nativeOnly

module A_ =

    [<AllowNullLiteral>]
    [<Interface>]
    type Page =
        abstract member a: string with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (a: string) : Page = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type PageAssertions =
        abstract member toA: unit -> unit

module B_ =

    [<AllowNullLiteral>]
    [<Interface>]
    type Page =
        abstract member b: string with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (b: string) : Page = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type PageAssertions =
        abstract member toB: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type Generic =
    abstract member toBe: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type M<'T> =
    abstract member not: M<'T> with get, set

module M =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit A_.PageAssertions
        abstract member not: M.OfPage with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage_1 =
        inherit B_.PageAssertions
        abstract member not: M.OfPage_1 with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit Generic
        abstract member not: M.OfUnknown with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
