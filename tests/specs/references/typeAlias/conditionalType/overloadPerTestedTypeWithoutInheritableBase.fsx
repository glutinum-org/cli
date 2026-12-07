module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Page) : Exports.Expect.MOfPage = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Locator) : Exports.Expect.MOfLocator = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Other) : Exports.Expect.MOfOther = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : Exports.Expect.MOfUnknown = nativeOnly
    [<Import("MyError", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member MyError () : MyError = nativeOnly
    [<Import("Klass", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Klass () : Klass = nativeOnly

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
type Other =
    abstract member x: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (x: float) : Other = nativeOnly

[<AllowNullLiteral>]
[<AbstractClass>]
[<Import("MyError", "REPLACE_ME_WITH_MODULE_NAME")>]
type MyError =
    inherit Exception
    abstract member code: float with get, set

[<AllowNullLiteral>]
[<Interface>]
[<Import("Klass", "REPLACE_ME_WITH_MODULE_NAME")>]
type Klass =
    abstract member run: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type M<'T> =
    abstract member not: M<'T> with get, set

module Exports =

    module Expect =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage =
            abstract member not: Exports.Expect.MOfPage with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfLocator =
            abstract member not: Exports.Expect.MOfLocator with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfOther =
            inherit Klass
            abstract member not: Exports.Expect.MOfOther with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfUnknown =
            abstract member not: Exports.Expect.MOfUnknown with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
