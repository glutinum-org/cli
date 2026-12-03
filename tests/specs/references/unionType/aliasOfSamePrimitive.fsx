module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("volume", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member volume (value: Decibels) : unit = nativeOnly
    [<Import("time", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member time (value: Seconds) : unit = nativeOnly
    [<Import("time", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member time (value: string) : unit = nativeOnly
    [<Import("note", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member note (value: Note) : unit = nativeOnly
    [<Import("note", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member note (value: string) : unit = nativeOnly

type Decibels =
    float

type Seconds =
    float

[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type Note =
    | C4
    | D4

[<AllowNullLiteral>]
[<Interface>]
type Opts =
    abstract member gain: float with get, set
    abstract member ``when``: Seconds option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (gain: float, ?``when``: Seconds) : Opts = nativeOnly

[<RequireQualifiedAccess>]
[<Erase>]
type Gain =
    | Decibels of Decibels
    | String of string

    [<Emit("$0")>]
    static member op_Implicit(value: Decibels) : Gain = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: Decibels) : Gain = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: string) : Gain = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string) : Gain = nativeOnly

    /// Unchecked, the value as <c>Decibels</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsDecibels: Decibels = nativeOnly

    /// Unchecked, the value as <c>String</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsString: string = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
