module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type MyObject =
    abstract member random: MyObject.Random with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (random: MyObject.Random) : MyObject = nativeOnly

module MyObject =

    type Random =
        delegate of min: float * ?max: float -> float

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
