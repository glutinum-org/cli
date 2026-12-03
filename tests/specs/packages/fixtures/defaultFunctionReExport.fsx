namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module UuidLike =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("MAX", "uuid-like")>]
        static member inline MAX: string = nativeOnly
        [<Import("parse", "uuid-like")>]
        static member parse (uuid: string) : JS.Uint8Array = nativeOnly
        [<Import("validate", "uuid-like")>]
        static member validate (uuid: obj) : bool = nativeOnly
        [<Import("Editor", "uuid-like"); EmitConstructor>]
        static member Editor (element: string) : Editor = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    [<Import("Editor", "uuid-like")>]
    type Editor =
        abstract member destroy: unit -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
