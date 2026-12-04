module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("funcA", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member funcA<'R> (task: Exports.FuncA.Task<'R>) : Thenable<'R> = nativeOnly
    [<Import("funcB", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member funcB<'R> (task: Exports.FuncB.Task<'R>) : Thenable<'R> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Thenable<'R> =
    interface end

module Exports =

    module FuncA =

        type Task<'R> =
            delegate of progress: obj * data: obj -> Thenable<'R>

    module FuncB =

        type Task<'R> =
            delegate of progress: obj * data: obj -> Thenable<'R> * Thenable<'R>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
