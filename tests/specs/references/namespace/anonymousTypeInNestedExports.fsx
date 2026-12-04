module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("f", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member f (``params``: Exports.F.Params) : unit = nativeOnly
    [<ImportAll("REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline mini
        with get () : mini_.Exports =
            nativeOnly

module mini_ =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Emit("$0.f($1...)")>]
        abstract member f<'T>: ``params``: mini_.Exports.F.Params<'T> -> unit

    module Exports =

        module F =

            [<AllowNullLiteral>]
            [<Interface>]
            type Params<'T> =
                abstract member a: 'T with get, set
                [<ParamObject; Emit("$0")>]
                static member Create (a: 'T) : Params<'T> = nativeOnly

module Exports =

    module F =

        [<AllowNullLiteral>]
        [<Interface>]
        type Params =
            abstract member a: string with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (a: string) : Params = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
