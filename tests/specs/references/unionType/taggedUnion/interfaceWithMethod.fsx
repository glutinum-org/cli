module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Circle =
    abstract member kind: string with get, set
    abstract member radius: float with get, set
    abstract member area: unit -> float
    [<ParamObject; Emit("$0")>]
    static member Create (kind: string, radius: float, area: (unit -> float)) : Circle = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Square =
    abstract member kind: string with get, set
    abstract member size: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (kind: string, size: float) : Square = nativeOnly

[<RequireQualifiedAccess>]
[<Erase>]
type Shape =
    | Circle of Circle
    | Square of Square

    [<Emit("$0")>]
    static member op_Implicit(value: Circle) : Shape = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: Circle) : Shape = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: Square) : Shape = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: Square) : Shape = nativeOnly

    /// Unchecked, the value as <c>Circle</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCircle: Circle = nativeOnly

    /// Unchecked, the value as <c>Square</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsSquare: Square = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
