module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("assert", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member ``assert`` (actual: string) : unit = nativeOnly
    [<Import("parseNumber", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member parseNumber (text: string) : float = nativeOnly
    [<Import("parseNumber", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member parseNumber (text: string, radix: float) : float = nativeOnly
    [<Import("format", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member format (value: float) : string = nativeOnly
    [<Import("both", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member both () : unit = nativeOnly
    [<Import("first", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member first () : unit = nativeOnly
    [<Import("direct", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member direct () : unit = nativeOnly
    [<Import("bothRenamed", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member bothRenamed () : unit = nativeOnly
    [<Import("second", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member second () : unit = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
