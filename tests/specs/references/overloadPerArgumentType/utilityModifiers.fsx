module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expectPartial", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectPartial (actual: Page) : PageAssertions.Partial = nativeOnly
    [<Import("expectPartial", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectPartial<'T> (actual: 'T) : ValueAssertions.Partial = nativeOnly
    [<Import("expectRequired", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectRequired (actual: Page) : PageAssertions.Required = nativeOnly
    [<Import("expectRequired", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectRequired<'T> (actual: 'T) : ValueAssertions.Required = nativeOnly
    [<Import("expectReadonly", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectReadonly (actual: Page) : PageAssertions.Readonly = nativeOnly
    [<Import("expectReadonly", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectReadonly<'T> (actual: 'T) : ValueAssertions.Readonly = nativeOnly
    [<Import("expectMutable", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectMutable (actual: Page) : Mutable.OfPageAssertions = nativeOnly
    [<Import("expectMutable", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectMutable<'T> (actual: 'T) : Mutable.OfValueAssertions = nativeOnly
    [<Import("expectSoft", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectSoft (actual: Page) : SoftMatchers.OfPage = nativeOnly
    [<Import("expectSoft", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectSoft<'T> (actual: 'T) : SoftMatchers.OfUnknown = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string

[<AllowNullLiteral>]
[<Interface>]
type PageAssertions =
    abstract member toHaveURL: url: string -> unit
    abstract member title: string with get, set
    abstract member timeout: float with get
    abstract member retries: float option with get, set
    abstract member toPass: (unit -> unit) option with get, set

[<AllowNullLiteral>]
[<Interface>]
type ValueAssertions =
    abstract member toBe: expected: obj -> unit
    abstract member message: string option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (toBe: (obj -> unit), ?message: string) : ValueAssertions = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Matchers<'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type Mutable<'T> =
    [<EmitIndexer>]
    abstract member Item: key: string -> obj with get, set

[<AllowNullLiteral>]
[<Interface>]
type SoftMatchers<'T> =
    abstract member soft: bool with get, set

module PageAssertions =

    [<AllowNullLiteral>]
    [<Interface>]
    type Partial =
        abstract member toHaveURL: (string -> unit) option with get, set
        abstract member title: string option with get, set
        abstract member timeout: float option with get
        abstract member retries: float option with get, set
        abstract member toPass: (unit -> unit) option with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Required =
        abstract member toHaveURL: url: string -> unit
        abstract member title: string with get, set
        abstract member timeout: float with get
        abstract member retries: float with get, set
        abstract member toPass: unit -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type Readonly =
        abstract member toHaveURL: url: string -> unit
        abstract member title: string with get
        abstract member timeout: float with get
        abstract member retries: float option with get
        abstract member toPass: (unit -> unit) option with get

module ValueAssertions =

    [<AllowNullLiteral>]
    [<Interface>]
    type Partial =
        abstract member toBe: (obj -> unit) option with get, set
        abstract member message: string option with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Required =
        abstract member toBe: expected: obj -> unit
        abstract member message: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Readonly =
        abstract member toBe: expected: obj -> unit
        abstract member message: string option with get

module Mutable =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPageAssertions =
        abstract member toHaveURL: url: string -> unit
        abstract member title: string with get, set
        abstract member timeout: float with get, set
        abstract member retries: float option with get, set
        abstract member toPass: (unit -> unit) option with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfValueAssertions =
        abstract member toBe: expected: obj -> unit
        abstract member message: string option with get, set

module SoftMatchers =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit PageAssertions.Required
        inherit Page.Partial
        abstract member soft: bool with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit ValueAssertions.Readonly
        abstract member soft: bool with get, set

module Page =

    [<AllowNullLiteral>]
    [<Interface>]
    type Partial =
        abstract member url: (unit -> string) option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
