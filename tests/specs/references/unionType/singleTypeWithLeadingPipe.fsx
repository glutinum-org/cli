module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type TypeLiteral =
    abstract member kind: string with get, set
    abstract member x: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (kind: string, x: float) : TypeLiteral = nativeOnly

type FunctionType =
    delegate of a: string * b: float -> unit

[<AllowNullLiteral>]
[<Interface>]
type Props =
    abstract member shape: Props.Shape with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (shape: Props.Shape) : Props = nativeOnly

module Props =

    [<AllowNullLiteral>]
    [<Interface>]
    type Shape =
        abstract member kind: string with get, set
        abstract member x: float with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (kind: string, x: float) : Shape = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
