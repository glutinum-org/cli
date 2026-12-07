module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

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

[<AllowNullLiteral>]
[<Interface>]
type Holder =
    abstract member tools: Holder.Tools with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (tools: Holder.Tools) : Holder = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Tools =
    abstract member expect<'T>: actual: 'T -> obj

type Returned =
    Returned.ReturnType

module Holder =

    [<AllowNullLiteral>]
    [<Interface>]
    type Tools =
        abstract member expect: actual: Page -> PageAssertions
        abstract member expect: actual: Locator -> LocatorAssertions
        abstract member expect<'T>: actual: 'T -> GenericAssertions
        [<ParamObject; Emit("$0")>]
        static member Create (expect: (Page -> PageAssertions)) : Tools = nativeOnly

module Returned =

    [<AllowNullLiteral>]
    [<Interface>]
    type ReturnType =
        abstract member expect<'T>: actual: 'T -> obj
        [<ParamObject; Emit("$0")>]
        static member Create (expect: (obj -> obj)) : ReturnType = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
