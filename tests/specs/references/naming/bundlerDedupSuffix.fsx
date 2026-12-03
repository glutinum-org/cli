module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type A_1 =
    abstract member x: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (x: float) : A_1 = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type B =
    abstract member a: A_1 with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (a: A_1) : B = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type _DOLLAR_Zod =
    abstract member y: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (y: string) : _DOLLAR_Zod = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
