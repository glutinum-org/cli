module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: A_.Page) : Exports.Expect.MOfPage = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: B_.Page) : Exports.Expect.MOfPage_1 = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : Exports.Expect.MOfUnknown = nativeOnly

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

module Exports =

    module Expect =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage =
            inherit A_.PageAssertions
            abstract member not: Exports.Expect.MOfPage with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage_1 =
            inherit B_.PageAssertions
            abstract member not: Exports.Expect.MOfPage_1 with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfUnknown =
            inherit Generic
            abstract member not: Exports.Expect.MOfUnknown with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
