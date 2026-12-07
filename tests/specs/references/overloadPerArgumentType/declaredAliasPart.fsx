module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Page) : MakeMatchers.OfPage = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Locator) : MakeMatchers.OfLocator = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : MakeMatchers.OfUnknown = nativeOnly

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
type GenericAssertions<'R> =
    abstract member toBe: expected: obj -> 'R

[<AllowNullLiteral>]
[<Interface>]
type FunctionAssertions =
    /// <summary>
    /// Retries the callback until it passes.
    /// </summary>
    abstract member toPass: ?options: FunctionAssertions.ToPass.Options -> JS.Promise<unit>

[<AllowNullLiteral>]
[<Interface>]
type Named =
    abstract member name: string with get, set
    abstract member toBe: expected: string -> unit
    [<ParamObject; Emit("$0")>]
    static member Create (name: string, toBe: (string -> unit)) : Named = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Callable =
    [<Emit("$0($1...)")>]
    abstract member Invoke: value: string -> unit
    abstract member label: string with get, set

[<AllowNullLiteral>]
[<Interface>]
type SpecificMatchers<'R, 'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type MakeMatchers<'R, 'T> =
    abstract member not: MakeMatchers<'R, 'T> with get, set

module FunctionAssertions =

    module ToPass =

        [<AllowNullLiteral>]
        [<Interface>]
        type Options =
            abstract member timeout: float option with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (?timeout: float) : Options = nativeOnly

module MakeMatchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions
        inherit FunctionAssertions
        abstract member not: MakeMatchers.OfPage with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfLocator =
        inherit GenericAssertions<unit>
        abstract member not: MakeMatchers.OfLocator with get, set
        abstract member name: string with get, set
        abstract member toBe: expected: string -> unit
        abstract member label: string with get, set
        [<Emit("$0($1...)")>]
        abstract member Invoke: value: string -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit GenericAssertions<unit>
        inherit FunctionAssertions
        abstract member not: MakeMatchers.OfUnknown with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
