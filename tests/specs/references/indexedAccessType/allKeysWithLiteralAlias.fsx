module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

type Decibels =
    float

[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type Note =
    | C4
    | D4

[<AllowNullLiteral>]
[<Interface>]
type UnitMap =
    abstract member number: float with get, set
    abstract member decibels: Decibels with get, set
    abstract member frequency: UnitMap.Frequency with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (number: float, decibels: Decibels, frequency: UnitMap.Frequency) : UnitMap = nativeOnly

[<RequireQualifiedAccess>]
[<Erase(CaseRules.None)>]
type Unit =
    | C4
    | D4
    | Case1 of float

    [<Emit("$0")>]
    static member op_Implicit(value: float) : Unit = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: float) : Unit = nativeOnly

    /// Unchecked, the value as <c>Case1</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase1: float = nativeOnly

module UnitMap =

    [<RequireQualifiedAccess>]
    [<Erase(CaseRules.None)>]
    type Frequency =
        | C4
        | D4
        | Case1 of float

        [<Emit("$0")>]
        static member op_Implicit(value: float) : Frequency = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: float) : Frequency = nativeOnly

        /// Unchecked, the value as <c>Case1</c> whatever case it holds
        [<Emit("$0")>]
        member _.AsCase1: float = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
