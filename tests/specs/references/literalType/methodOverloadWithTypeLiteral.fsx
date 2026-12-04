module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type TelemetryLogger =
    abstract member logError: ?data: TelemetryLogger.LogError.Data -> unit
    abstract member logError: error: Exception * ?data: TelemetryLogger.LogError.Data_1 -> unit

module TelemetryLogger =

    module LogError =

        [<AllowNullLiteral>]
        [<Interface>]
        type Data =
            abstract member encoding: string option with get
            [<ParamObject; Emit("$0")>]
            static member Create (?encoding: string) : Data = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Data_1 =
            abstract member permissions: ResizeArray<string> option with get
            [<ParamObject; Emit("$0")>]
            static member Create (?permissions: ResizeArray<string>) : Data_1 = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
