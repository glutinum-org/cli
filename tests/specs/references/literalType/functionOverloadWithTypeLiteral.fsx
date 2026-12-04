module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("openTextDocument", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member openTextDocument (?options: Exports.OpenTextDocument.Options) : obj = nativeOnly
    [<Import("openTextDocument", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member openTextDocument (prefix: string, ?options: Exports.OpenTextDocument.Options_1) : obj = nativeOnly

module Exports =

    module OpenTextDocument =

        [<AllowNullLiteral>]
        [<Interface>]
        type Options =
            abstract member encoding: string option with get
            [<ParamObject; Emit("$0")>]
            static member Create (?encoding: string) : Options = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Options_1 =
            abstract member permissions: ResizeArray<string> option with get
            [<ParamObject; Emit("$0")>]
            static member Create (?permissions: ResizeArray<string>) : Options_1 = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
