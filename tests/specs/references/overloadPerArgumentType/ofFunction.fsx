module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Page) : PageAssertions = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Locator) : LocatorAssertions = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : GenericAssertions = nativeOnly
    [<ImportAll("REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline soft
        with get () : soft_.Exports =
            nativeOnly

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

module soft_ =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Emit("$0.expect($1...)")>]
        abstract member expect: actual: Page -> PageAssertions
        [<Emit("$0.expect($1...)")>]
        abstract member expect: actual: Locator -> LocatorAssertions
        [<Emit("$0.expect($1...)")>]
        abstract member expect<'T>: actual: 'T -> GenericAssertions

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
