module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("foo", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member foo (``use``: Exports.Foo.Use) : unit = nativeOnly
    [<Import("foo", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member foo (``use``: Exports.Foo.Use_1) : unit = nativeOnly

module Exports =

    module Foo =

        [<AllowNullLiteral>]
        [<Interface>]
        type Use =
            abstract member a: string with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (a: string) : Use = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Use_1 =
            abstract member b: float with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (b: float) : Use_1 = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
