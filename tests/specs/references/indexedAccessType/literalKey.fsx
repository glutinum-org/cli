module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Types NuGet package to your project
open Glutinum.Types.TypeScript

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("ensure", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member ensure<'T, 'K> (target: 'T, key: 'K) : obj = nativeOnly
    [<Import("asDocumentation", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member asDocumentation (value: ResizeArray<Exports.AsDocumentation.Value.Item>) : unit = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type CodeActionProviderMetadata =
    abstract member documentation: ReadonlyArray<CodeActionProviderMetadata.Documentation> with get
    abstract member providedCodeActionKinds: ReadonlyArray<string> option with get
    [<ParamObject; Emit("$0")>]
    static member Create (documentation: ResizeArray<CodeActionProviderMetadata.Documentation>, ?providedCodeActionKinds: ResizeArray<string>) : CodeActionProviderMetadata = nativeOnly

type Documentation =
    ReadonlyArray<Documentation.Item>

module CodeActionProviderMetadata =

    [<AllowNullLiteral>]
    [<Interface>]
    type Documentation =
        abstract member kind: string with get
        abstract member command: string with get
        [<ParamObject; Emit("$0")>]
        static member Create (kind: string, command: string) : Documentation = nativeOnly

module Documentation =

    [<AllowNullLiteral>]
    [<Interface>]
    type Item =
        abstract member kind: string with get
        abstract member command: string with get
        [<ParamObject; Emit("$0")>]
        static member Create (kind: string, command: string) : Item = nativeOnly

module Exports =

    module AsDocumentation =

        module Value =

            [<AllowNullLiteral>]
            [<Interface>]
            type Item =
                abstract member kind: string with get
                abstract member command: string with get
                [<ParamObject; Emit("$0")>]
                static member Create (kind: string, command: string) : Item = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
