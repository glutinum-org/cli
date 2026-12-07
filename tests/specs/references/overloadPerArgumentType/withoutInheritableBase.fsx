module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Page) : M.OfPage = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Locator) : MyError = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Other) : M.OfOther = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : M.OfUnknown = nativeOnly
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

module M =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit JS.Promise<unit>
        abstract member not: M.OfPage with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfOther =
        inherit Klass
        abstract member not: M.OfOther with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit JS.Map<string, float>
        abstract member not: M.OfUnknown with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
