module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Progress =
    abstract member withProgress: task: Progress.WithProgress.Task -> unit
    abstract member withProgress: task: Progress.WithProgress.Task_1 -> unit

module Progress =

    module WithProgress =

        type Task =
            delegate of progress: obj * data: obj -> bool

        type Task_1 =
            delegate of progress: obj * data: obj -> string

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
