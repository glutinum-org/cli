module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect (actual: Page) : PageAssertions.Partial = nativeOnly
    [<Import("expect", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expect<'T> (actual: 'T) : ValueAssertions.Partial = nativeOnly
    [<Import("expectWithout", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectWithout (actual: Page) : PageAssertions.Omit = nativeOnly
    [<Import("expectWithout", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectWithout<'T> (actual: 'T) : ValueAssertions.Omit = nativeOnly
    [<Import("expectRecord", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectRecord (actual: Page) : PageAssertions.Record = nativeOnly
    [<Import("expectRecord", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectRecord<'T> (actual: 'T) : ValueAssertions.Record = nativeOnly
    [<Import("expectIndexed", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectIndexed (actual: Page) : PageAssertions.RecordOfString = nativeOnly
    [<Import("expectIndexed", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectIndexed<'T> (actual: 'T) : ValueAssertions.RecordOfString = nativeOnly
    [<Import("expectLists", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectLists (actual: Page) : Exports.ExpectLists.RecordOfPage = nativeOnly
    [<Import("expectLists", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member expectLists<'T> (actual: 'T) : Exports.ExpectLists.RecordOfUnknown = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string

[<AllowNullLiteral>]
[<Interface>]
type PageAssertions =
    abstract member toHaveURL: url: string -> unit
    abstract member toHaveTitle: title: string -> unit

[<AllowNullLiteral>]
[<Interface>]
type ValueAssertions =
    abstract member toBe: expected: obj -> unit
    abstract member toEqual: expected: obj -> unit

[<AllowNullLiteral>]
[<Interface>]
type Matchers<'T> =
    interface end

module Exports =

    module ExpectLists =

        [<AllowNullLiteral>]
        [<Interface>]
        type RecordOfPage =
            abstract member first: ResizeArray<PageAssertions> with get, set
            abstract member second: ResizeArray<PageAssertions> with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type RecordOfUnknown =
            abstract member first: ResizeArray<ValueAssertions> with get, set
            abstract member second: ResizeArray<ValueAssertions> with get, set

module PageAssertions =

    [<AllowNullLiteral>]
    [<Interface>]
    type Partial =
        abstract member toHaveURL: (string -> unit) option with get, set
        abstract member toHaveTitle: (string -> unit) option with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Omit =
        abstract member toHaveURL: url: string -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type Record =
        abstract member first: PageAssertions with get, set
        abstract member second: PageAssertions with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type RecordOfString =
        [<EmitIndexer>]
        abstract member Item: x: string -> PageAssertions with get, set

module ValueAssertions =

    [<AllowNullLiteral>]
    [<Interface>]
    type Partial =
        abstract member toBe: (obj -> unit) option with get, set
        abstract member toEqual: (obj -> unit) option with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Omit =
        abstract member toBe: expected: obj -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type Record =
        abstract member first: ValueAssertions with get, set
        abstract member second: ValueAssertions with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type RecordOfString =
        [<EmitIndexer>]
        abstract member Item: x: string -> ValueAssertions with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
