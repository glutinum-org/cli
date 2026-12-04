module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("withProgress", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member withProgress<'R> (task: Exports.WithProgress.Task) : unit = nativeOnly
    [<Import("withProgress", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member withProgress<'R> (task: Exports.WithProgress.Task_1<'R>) : unit = nativeOnly

module Exports =

    module WithProgress =

        type Task =
            delegate of progress: obj * data: obj -> bool

        type Task_1<'R> =
            delegate of progress: obj * data: obj -> U2<string, JS.Promise<'R>>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
