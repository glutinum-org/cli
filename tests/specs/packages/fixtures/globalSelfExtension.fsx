namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module GlobalSelfExtension =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("Howler", "global-self-extension")>]
        static member inline Howler: GlobalSelfExtension.HowlerGlobal = nativeOnly
        [<Import("Howl", "global-self-extension"); EmitConstructor>]
        static member Howl (src: string) : Howl = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    [<Import("Howl", "global-self-extension")>]
    type Howl =
        abstract member play: unit -> float

    [<AllowNullLiteral>]
    [<Interface>]
    type HowlerGlobal =
        abstract member volume: unit -> float

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
