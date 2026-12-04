module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type HighlightResult =
    abstract member value: string with get, set
    abstract member secondBest: HighlightResult.SecondBest option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (value: string, ?secondBest: HighlightResult.SecondBest_1) : HighlightResult = nativeOnly

module HighlightResult =

    [<AllowNullLiteral>]
    [<Interface>]
    type SecondBest =
        abstract member value: string with get, set
        abstract member secondBest: HighlightResult.SecondBest.SecondBest option with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (value: string, ?secondBest: HighlightResult.SecondBest.SecondBest) : SecondBest = nativeOnly

    module SecondBest =

        [<AllowNullLiteral>]
        [<Interface>]
        type SecondBest =
            abstract member value: string with get, set
            abstract member secondBest: obj option with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (value: string, ?secondBest: obj) : SecondBest = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type SecondBest_1 =
        abstract member value: string with get, set
        abstract member secondBest: HighlightResult.SecondBest.SecondBest option with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (value: string, ?secondBest: HighlightResult.SecondBest.SecondBest) : SecondBest_1 = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
