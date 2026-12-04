module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("stat", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member stat (path: string, ?options: Exports.Stat.Options) : string = nativeOnly
    [<Import("stat", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member stat (path: string, options: Exports.Stat.Options_1) : float = nativeOnly
    [<Import("stat", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member stat (path: string, options: Exports.Stat.Options_2, ?extra: string) : bool = nativeOnly

module Exports =

    module Stat =

        [<AllowNullLiteral>]
        [<Interface>]
        type Options =
            abstract member bigint: bool with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (bigint: bool) : Options = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Options_1 =
            abstract member bigint: bool with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (bigint: bool) : Options_1 = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Options_2 =
            abstract member bigint: bool with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (bigint: bool) : Options_2 = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
