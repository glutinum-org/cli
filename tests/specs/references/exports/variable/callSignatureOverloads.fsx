module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("injectStore", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member injectStore (storeFactory: string) : float = nativeOnly
    [<Import("injectStore", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member injectStore () : float = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
