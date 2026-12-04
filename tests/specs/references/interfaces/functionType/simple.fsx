module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type AlertStatic =
    abstract member alert: AlertStatic.Alert with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (alert: AlertStatic.Alert) : AlertStatic = nativeOnly

module AlertStatic =

    type Alert =
        delegate of title: string * ?message: string -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
