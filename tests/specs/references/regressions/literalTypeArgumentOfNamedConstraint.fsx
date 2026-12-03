module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Types NuGet package to your project
open Glutinum.Types.TypeScript

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("html", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline html: Exports.html__.Type = nativeOnly
    [<Import("svg", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member svg (strings: TemplateStringsArray) : TemplateResult<ResultType> = nativeOnly
    [<Import("any", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member any (strings: TemplateStringsArray) : TemplateResult = nativeOnly

[<RequireQualifiedAccess>]
type ResultType =
    | ``1`` = 1
    | ``2`` = 2

[<AllowNullLiteral>]
[<Interface>]
type UncompiledTemplateResult<'T> =
    abstract member ``_$litType$``: 'T with get, set
    abstract member strings: ResizeArray<string> with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``_$litType$``: 'T, strings: ResizeArray<string>) : UncompiledTemplateResult<'T> = nativeOnly

type TemplateResult<'T> =
    UncompiledTemplateResult<'T>

type UncompiledTemplateResult =
    UncompiledTemplateResult<ResultType>

type TemplateResult =
    TemplateResult<ResultType>

module Exports =

    module html__ =

        type Type =
            delegate of strings: TemplateStringsArray * [<ParamArray>] values: obj [] -> TemplateResult<ResultType>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
