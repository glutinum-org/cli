module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type ShapeBase =
    abstract member id: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (id: string) : ShapeBase = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Circle =
    inherit ShapeBase
    abstract member kind: string with get, set
    abstract member radius: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (id: string, kind: string, radius: float) : Circle = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Square =
    inherit ShapeBase
    abstract member kind: string with get, set
    abstract member size: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (id: string, kind: string, size: float) : Square = nativeOnly

[<RequireQualifiedAccess>]
[<TypeScriptTaggedUnion("kind", CaseRules.None)>]
type Shape =
    | circle of id: string * radius: float
    | square of id: string * size: float

    [<Emit("$0")>]
    static member op_Implicit(value: Circle) : Shape = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: Circle) : Shape = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: Square) : Shape = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: Square) : Shape = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
