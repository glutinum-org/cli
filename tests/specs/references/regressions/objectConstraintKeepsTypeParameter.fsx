module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("makeAutoObservable", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member makeAutoObservable<'T> (target: 'T) : 'T = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
