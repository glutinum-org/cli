module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("scale", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member scale (value: Exports.Scale.Value) : unit = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Foo =
    abstract member a: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (a: string) : Foo = nativeOnly

[<RequireQualifiedAccess>]
[<Erase(CaseRules.None)>]
type WithNumber =
    | auto
    | Case1 of float

    [<Emit("$0")>]
    static member op_Implicit(value: float) : WithNumber = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: float) : WithNumber = nativeOnly

    /// Unchecked, the value as <c>Case1</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase1: float = nativeOnly

[<RequireQualifiedAccess>]
[<Erase(CaseRules.None)>]
type WithString =
    | black
    | red
    | Case1 of string

    [<Emit("$0")>]
    static member op_Implicit(value: string) : WithString = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string) : WithString = nativeOnly

    /// Unchecked, the value as <c>Case1</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase1: string = nativeOnly

[<RequireQualifiedAccess>]
[<Erase(CaseRules.None)>]
type WithInterface =
    | none
    | Case1 of Foo

    [<Emit("$0")>]
    static member op_Implicit(value: Foo) : WithInterface = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: Foo) : WithInterface = nativeOnly

    /// Unchecked, the value as <c>Case1</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase1: Foo = nativeOnly

[<RequireQualifiedAccess>]
[<Erase(CaseRules.None)>]
type WithTypeLiteral =
    | none
    | Case1 of WithTypeLiteral.Cases.Case1

    [<Emit("$0")>]
    static member op_Implicit(value: WithTypeLiteral.Cases.Case1) : WithTypeLiteral = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: WithTypeLiteral.Cases.Case1) : WithTypeLiteral = nativeOnly

    /// Unchecked, the value as <c>Case1</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase1: WithTypeLiteral.Cases.Case1 = nativeOnly

[<RequireQualifiedAccess>]
[<Erase(CaseRules.None)>]
type WithBooleanLiteralAndUndefined =
    | auto
    | [<CompiledValue(true)>] True
    | Case1 of ResizeArray<string>

    [<Emit("$0")>]
    static member op_Implicit(value: ResizeArray<string>) : WithBooleanLiteralAndUndefined = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: ResizeArray<string>) : WithBooleanLiteralAndUndefined = nativeOnly

    /// Unchecked, the value as <c>Case1</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase1: ResizeArray<string> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Props =
    abstract member colorScale: Props.ColorScale option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (?colorScale: Props.ColorScale) : Props = nativeOnly

module WithTypeLiteral =

    module Cases =

        [<AllowNullLiteral>]
        [<Interface>]
        type Case1 =
            abstract member x: string with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (x: string) : Case1 = nativeOnly

module Props =

    [<RequireQualifiedAccess>]
    [<Erase(CaseRules.None)>]
    type ColorScale =
        | grayscale
        | blue
        | Case1 of ResizeArray<string>

        [<Emit("$0")>]
        static member op_Implicit(value: ResizeArray<string>) : ColorScale = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: ResizeArray<string>) : ColorScale = nativeOnly

        /// Unchecked, the value as <c>Case1</c> whatever case it holds
        [<Emit("$0")>]
        member _.AsCase1: ResizeArray<string> = nativeOnly

module Exports =

    module Scale =

        [<RequireQualifiedAccess>]
        [<Erase(CaseRules.None)>]
        type Value =
            | grayscale
            | blue
            | Case1 of float

            [<Emit("$0")>]
            static member op_Implicit(value: float) : Value = nativeOnly

            [<Emit("$0")>]
            static member op_ErasedCast(value: float) : Value = nativeOnly

            /// Unchecked, the value as <c>Case1</c> whatever case it holds
            [<Emit("$0")>]
            member _.AsCase1: float = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
