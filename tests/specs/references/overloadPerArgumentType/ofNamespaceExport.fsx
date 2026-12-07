module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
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
        [<Emit("$0.check($1...)")>]
        abstract member check: actual: Page -> PageAssertions
        [<Emit("$0.check($1...)")>]
        abstract member check: actual: Locator -> LocatorAssertions
        [<Emit("$0.check($1...)")>]
        abstract member check<'T>: actual: 'T -> GenericAssertions

[<AllowNullLiteral>]
[<Interface>]
type Picked =
    abstract member check: actual: Page -> PageAssertions
    abstract member check: actual: Locator -> LocatorAssertions
    abstract member check<'T>: actual: 'T -> GenericAssertions

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
