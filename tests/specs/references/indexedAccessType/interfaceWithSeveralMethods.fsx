module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type ConfigTypeMap =
    abstract member methodA: U2<string, float> with get, set
    abstract member methodB: bool with get, set
    abstract member methodC: bool with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (methodA: string, methodB: bool, methodC: bool) : ConfigTypeMap = nativeOnly
    [<ParamObject; Emit("$0")>]
    static member Create (methodA: float, methodB: bool, methodC: bool) : ConfigTypeMap = nativeOnly

[<RequireQualifiedAccess>]
[<Erase>]
type ConfigType =
    | String of string
    | Number of float
    | Bool of bool

    [<Emit("$0")>]
    static member op_Implicit(value: string) : ConfigType = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string) : ConfigType = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: float) : ConfigType = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: float) : ConfigType = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: bool) : ConfigType = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: bool) : ConfigType = nativeOnly

    /// Unchecked, the value as <c>String</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsString: string = nativeOnly

    /// Unchecked, the value as <c>Number</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsNumber: float = nativeOnly

    /// Unchecked, the value as <c>Bool</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsBool: bool = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
