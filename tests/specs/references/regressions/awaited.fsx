module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("fire", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member fire<'T> (title: string) : JS.Promise<'T> = nativeOnly
    [<Import("fire", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member fire (title: string) : JS.Promise<obj> = nativeOnly
    [<Import("load", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member load<'T> (p: JS.Promise<'T>) : 'T = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
