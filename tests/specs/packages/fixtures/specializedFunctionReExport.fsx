namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module SpecializedReExport =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("expect", "specialized-re-export")>]
        static member expect (actual: SpecializedReExport.matchers.Page) : SpecializedReExport.matchers.PageAssertions = nativeOnly
        [<Import("expect", "specialized-re-export")>]
        static member expect (actual: SpecializedReExport.matchers.Locator) : SpecializedReExport.matchers.LocatorAssertions = nativeOnly
        [<Import("expect", "specialized-re-export")>]
        static member expect<'T> (actual: 'T) : SpecializedReExport.matchers.GenericAssertions = nativeOnly
        [<Import("expectStar", "specialized-re-export")>]
        static member expectStar (actual: SpecializedReExport.matchers.Page) : SpecializedReExport.matchers.PageAssertions = nativeOnly
        [<Import("expectStar", "specialized-re-export")>]
        static member expectStar (actual: SpecializedReExport.matchers.Locator) : SpecializedReExport.matchers.LocatorAssertions = nativeOnly
        [<Import("expectStar", "specialized-re-export")>]
        static member expectStar<'T> (actual: 'T) : SpecializedReExport.matchers.GenericAssertions = nativeOnly
        [<Import("expectDefault", "specialized-re-export")>]
        static member expectDefault (actual: SpecializedReExport.matchers.Page) : SpecializedReExport.matchers.PageAssertions = nativeOnly
        [<Import("expectDefault", "specialized-re-export")>]
        static member expectDefault (actual: SpecializedReExport.matchers.Locator) : SpecializedReExport.matchers.LocatorAssertions = nativeOnly
        [<Import("expectDefault", "specialized-re-export")>]
        static member expectDefault<'T> (actual: 'T) : SpecializedReExport.matchers.GenericAssertions = nativeOnly

    module ``default`` =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<ImportDefault("specialized-re-export/default.js")>]
            static member expectDefault (actual: SpecializedReExport.matchers.Page) : SpecializedReExport.matchers.PageAssertions = nativeOnly
            [<ImportDefault("specialized-re-export/default.js")>]
            static member expectDefault (actual: SpecializedReExport.matchers.Locator) : SpecializedReExport.matchers.LocatorAssertions = nativeOnly
            [<ImportDefault("specialized-re-export/default.js")>]
            static member expectDefault<'T> (actual: 'T) : SpecializedReExport.matchers.GenericAssertions = nativeOnly

    module matchers =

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

    module named =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Import("expect", "specialized-re-export/named.js")>]
            static member expect (actual: SpecializedReExport.matchers.Page) : SpecializedReExport.matchers.PageAssertions = nativeOnly
            [<Import("expect", "specialized-re-export/named.js")>]
            static member expect (actual: SpecializedReExport.matchers.Locator) : SpecializedReExport.matchers.LocatorAssertions = nativeOnly
            [<Import("expect", "specialized-re-export/named.js")>]
            static member expect<'T> (actual: 'T) : SpecializedReExport.matchers.GenericAssertions = nativeOnly

    module star =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Import("expectStar", "specialized-re-export/star.js")>]
            static member expectStar (actual: SpecializedReExport.matchers.Page) : SpecializedReExport.matchers.PageAssertions = nativeOnly
            [<Import("expectStar", "specialized-re-export/star.js")>]
            static member expectStar (actual: SpecializedReExport.matchers.Locator) : SpecializedReExport.matchers.LocatorAssertions = nativeOnly
            [<Import("expectStar", "specialized-re-export/star.js")>]
            static member expectStar<'T> (actual: 'T) : SpecializedReExport.matchers.GenericAssertions = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
