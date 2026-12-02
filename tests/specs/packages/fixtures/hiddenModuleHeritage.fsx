namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module HiddenModuleHeritage =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("api", "hidden-module-heritage")>]
        static member inline api: HiddenModuleHeritage.Api = nativeOnly
        [<Import("contains", "hidden-module-heritage")>]
        static member contains (container: string, contained: string) : bool = nativeOnly

    type HelpersType =
        obj

    [<AllowNullLiteral>]
    [<Interface>]
    type Api =
        abstract member html: ?options: string -> string
        abstract member contains: container: string * contained: string -> bool
        abstract member root: unit -> string

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
