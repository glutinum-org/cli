module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("show", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member show (?options: Exports.Show.Options) : unit = nativeOnly

module Exports =

    module Show =

        [<AllowNullLiteral>]
        [<Interface>]
        type Options =
            abstract member value: U2<bool, string> with get, set
            abstract member delay: float option with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (value: bool, ?delay: float) : Options = nativeOnly
            [<ParamObject; Emit("$0")>]
            static member Create (value: string, ?delay: float) : Options = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
