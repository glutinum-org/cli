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
            abstract member clamp: Exports.OpenTextDocument.Options.Clamp with get
            [<ParamObject; Emit("$0")>]
            static member Create (clamp: Exports.OpenTextDocument.Options.Clamp, ?encoding: string) : Options = nativeOnly

        module Options =

            [<AllowNullLiteral>]
            [<Interface>]
            type Clamp =
                abstract member min: float with get
                abstract member max: float with get
                [<ParamObject; Emit("$0")>]
                static member Create (min: float, max: float) : Clamp = nativeOnly

            [<AllowNullLiteral>]
            [<Interface>]
            type Clamp_1 =
                abstract member min: float with get
                [<ParamObject; Emit("$0")>]
                static member Create (min: float) : Clamp_1 = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Options_1 =
            abstract member encoding: string option with get
            abstract member clamp: Exports.OpenTextDocument.Options.Clamp_1 with get
            [<ParamObject; Emit("$0")>]
            static member Create (clamp: Exports.OpenTextDocument.Options.Clamp_1, ?encoding: string) : Options_1 = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
