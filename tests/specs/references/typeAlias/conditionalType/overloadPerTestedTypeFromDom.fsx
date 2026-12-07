module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: HTMLElement) : ElementAssertions = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : ValueAssertions = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type ElementAssertions =
    abstract member toBeVisible: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type DateAssertions =
    abstract member toBeToday: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type ValueAssertions =
    abstract member toBe: expected: obj -> unit

[<AllowNullLiteral>]
[<Interface>]
type Matchers<'T> =
    interface end

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
