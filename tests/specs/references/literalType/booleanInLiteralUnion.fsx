module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Options =
    abstract member colorMode: Options.ColorMode option with get, set
    abstract member mode: Options.Mode option with get, set
    abstract member plain: U2<string, bool> option with get, set
    abstract member withNumber: Options.WithNumber option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (?colorMode: Options.ColorMode, ?mode: Options.Mode, ?withNumber: Options.WithNumber) : Options = nativeOnly
    [<ParamObject; Emit("$0")>]
    static member Create (plain: string, ?colorMode: Options.ColorMode, ?mode: Options.Mode, ?withNumber: Options.WithNumber) : Options = nativeOnly
    [<ParamObject; Emit("$0")>]
    static member Create (plain: bool, ?colorMode: Options.ColorMode, ?mode: Options.Mode, ?withNumber: Options.WithNumber) : Options = nativeOnly

module Options =

    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type ColorMode =
        | [<CompiledValue(true)>] True
        | [<CompiledValue(false)>] False
        | auto

    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type Mode =
        | strip
        | transform
        | [<CompiledValue(false)>] False

    [<RequireQualifiedAccess>]
    [<Erase(CaseRules.None)>]
    type WithNumber =
        | IPv4
        | IPv6
        | Case1 of float

        [<Emit("$0")>]
        static member op_Implicit(value: float) : WithNumber = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: float) : WithNumber = nativeOnly

        /// Unchecked, the value as <c>Case1</c> whatever case it holds
        [<Emit("$0")>]
        member _.AsCase1: float = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
