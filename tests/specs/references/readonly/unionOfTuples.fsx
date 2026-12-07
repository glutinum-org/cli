module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type DotOptions =
    abstract member color: bool with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (color: bool) : DotOptions = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type HtmlOptions =
    abstract member ``open``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``open``: string) : HtmlOptions = nativeOnly

[<RequireQualifiedAccess>]
[<Erase>]
type ReporterDescription =
    | Case1 of ResizeArray<string>
    | Case2 of string * DotOptions
    | Case3 of string * HtmlOptions
    | Case4 of string * obj

    [<Emit("$0")>]
    static member op_Implicit(value: ResizeArray<string>) : ReporterDescription = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: ResizeArray<string>) : ReporterDescription = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: string * DotOptions) : ReporterDescription = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string * DotOptions) : ReporterDescription = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: string * HtmlOptions) : ReporterDescription = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string * HtmlOptions) : ReporterDescription = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: string * obj) : ReporterDescription = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: string * obj) : ReporterDescription = nativeOnly

    /// Unchecked, the value as <c>Case1</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase1: ResizeArray<string> = nativeOnly

    /// Unchecked, the value as <c>Case2</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase2: string * DotOptions = nativeOnly

    /// Unchecked, the value as <c>Case3</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase3: string * HtmlOptions = nativeOnly

    /// Unchecked, the value as <c>Case4</c> whatever case it holds
    [<Emit("$0")>]
    member _.AsCase4: string * obj = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Config =
    abstract member reporter: ResizeArray<ReporterDescription> with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (reporter: ResizeArray<ReporterDescription>) : Config = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
