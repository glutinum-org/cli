module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Element =
    abstract member id: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (id: string) : Element = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type InputElement =
    inherit Element
    abstract member value: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (id: string, value: string) : InputElement = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type ElementAssertions =
    abstract member toHaveId: id: string -> unit

[<AllowNullLiteral>]
[<Interface>]
type InputAssertions =
    abstract member toHaveValue: value: string -> unit

[<AllowNullLiteral>]
[<Interface>]
type ValueAssertions =
    abstract member toBe: expected: obj -> unit

[<AllowNullLiteral>]
[<Interface>]
type Matchers<'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type Expect =
    abstract member check: actual: InputElement -> InputAssertions
    abstract member check: actual: Element -> ElementAssertions
    abstract member check<'T>: actual: 'T -> ValueAssertions

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
