module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("readdir", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member readdir (path: string, options: Exports.Readdir.Options) : ResizeArray<string> = nativeOnly
    [<Import("readdir", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member readdir (path: string, options: Exports.Readdir.Options_1) : ResizeArray<string> = nativeOnly

module Exports =

    module Readdir =

        [<RequireQualifiedAccess>]
        [<Erase(CaseRules.None)>]
        type Options =
            | buffer
            | Case1 of Exports.Readdir.Options.Cases.Case1

            [<Emit("$0")>]
            static member op_Implicit(value: Exports.Readdir.Options.Cases.Case1) : Options = nativeOnly

            [<Emit("$0")>]
            static member op_ErasedCast(value: Exports.Readdir.Options.Cases.Case1) : Options = nativeOnly

            /// Unchecked, the value as <c>Case1</c> whatever case it holds
            [<Emit("$0")>]
            member _.AsCase1: Exports.Readdir.Options.Cases.Case1 = nativeOnly

        module Options =

            module Cases =

                [<AllowNullLiteral>]
                [<Interface>]
                type Case1 =
                    abstract member encoding: string with get, set
                    abstract member withFileTypes: bool option with get, set
                    [<ParamObject; Emit("$0")>]
                    static member Create (encoding: string, ?withFileTypes: bool) : Case1 = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Options_1 =
            abstract member encoding: string option with get, set
            abstract member withFileTypes: bool with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (withFileTypes: bool, ?encoding: string) : Options_1 = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
