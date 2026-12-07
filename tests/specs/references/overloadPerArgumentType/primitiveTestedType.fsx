module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Box<'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type Boxes =
    abstract member box: value: string -> Boxes.Box
    abstract member box<'T>: value: 'T -> Boxes.Box_1<'T>
    abstract member wrap<'T>: value: 'T -> Boxes.Wrap<'T>

module Boxes =

    [<AllowNullLiteral>]
    [<Interface>]
    type Box =
        abstract member text: string with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (text: string) : Box = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type Box_1<'T> =
        abstract member value: 'T with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (value: 'T) : Box_1<'T> = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type Wrap<'T> =
        abstract member value: 'T with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (value: 'T) : Wrap<'T> = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
