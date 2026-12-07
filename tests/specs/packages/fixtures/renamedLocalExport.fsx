namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module RenamedLocalExport =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("check", "renamed-local-export")>]
        static member check (actual: RenamedLocalExport.matchers.Page) : RenamedLocalExport.matchers.PageAssertions = nativeOnly
        [<Import("check", "renamed-local-export")>]
        static member check<'T> (actual: 'T) : RenamedLocalExport.matchers.ValueAssertions = nativeOnly
        [<Import("parseNumber", "renamed-local-export")>]
        static member parseNumber (text: string) : float = nativeOnly
        [<Import("parseNumber", "renamed-local-export")>]
        static member parseNumber (text: string, radix: float) : float = nativeOnly
        [<Import("formatValue", "renamed-local-export")>]
        static member formatValue (value: float) : string = nativeOnly
        [<Import("format", "renamed-local-export")>]
        static member format (date: string, ?options: RenamedLocalExport.format.FormatOptions) : string = nativeOnly
        [<Import("formatDate", "renamed-local-export")>]
        static member formatDate (date: string, ?options: RenamedLocalExport.format.FormatOptions) : string = nativeOnly
        [<Import("HttpClient", "renamed-local-export"); EmitConstructor>]
        static member HttpClient (options: RenamedLocalExport.Options) : HttpClient = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type Options =
        abstract member tag: string with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (tag: string) : Options = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    [<Import("HttpClient", "renamed-local-export")>]
    type HttpClient =
        abstract member send: unit -> unit

    type ClientOptions =
        Options

    type Client =
        HttpClient

    type FormatDateOptions =
        RenamedLocalExport.format.FormatOptions

    type FormatOptions =
        RenamedLocalExport.format.FormatOptions

    module format =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Import("formatDate", "renamed-local-export/format.js")>]
            static member formatDate (date: string, ?options: RenamedLocalExport.format.FormatOptions) : string = nativeOnly
            [<Import("format", "renamed-local-export/format.js")>]
            static member format (date: string, ?options: RenamedLocalExport.format.FormatOptions) : string = nativeOnly

        type FormatDateOptions =
            FormatOptions

        [<AllowNullLiteral>]
        [<Interface>]
        type FormatOptions =
            abstract member locale: string option with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (?locale: string) : FormatOptions = nativeOnly

    module matchers =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Import("format", "renamed-local-export/matchers.js")>]
            static member format (value: float) : string = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Page =
            abstract member url: unit -> string

        [<AllowNullLiteral>]
        [<Interface>]
        type PageAssertions =
            abstract member toHaveURL: url: string -> unit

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
