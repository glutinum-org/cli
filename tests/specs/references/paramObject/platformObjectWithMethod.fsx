module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Point", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline Point: Exports.Point__.Type = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Point", "REPLACE_ME_WITH_MODULE_NAME")>]
type Point =
    abstract member x: float with get, set
    abstract member matrixTransform: matrix: string -> Point

[<AllowNullLiteral>]
[<Interface>]
type Size =
    abstract member width: float with get
    abstract member scale: factor: float -> Size

module Exports =

    module Point__ =

        [<AllowNullLiteral>]
        [<Interface>]
        type Type =
            abstract member prototype: Point with get, set
            [<EmitConstructor>]
            abstract member Create: ?x: float -> Point

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
