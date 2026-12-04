module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Test =
    abstract member callback: (Test.Callback.Params -> unit) with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (callback: (Test.Callback.Params -> unit)) : Test = nativeOnly

module Test =

    module Callback =

        [<AllowNullLiteral>]
        [<Interface>]
        type Params =
            abstract member table: string with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (table: string) : Params = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
