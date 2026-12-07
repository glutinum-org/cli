module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

type Seconds =
    float

[<AllowNullLiteral>]
[<Interface>]
type Scheduler<'ValueType> =
    abstract member callback: Scheduler.Callback<'ValueType> with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (callback: Scheduler.Callback<'ValueType>) : Scheduler<'ValueType> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type NumberScheduler =
    abstract member callback: NumberScheduler.Callback with get, set
    abstract member name: string with get, set

module Scheduler =

    type Callback<'ValueType> =
        delegate of time: Seconds * ?value: 'ValueType -> unit

module NumberScheduler =

    type Callback =
        delegate of time: Seconds * ?value: float -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
