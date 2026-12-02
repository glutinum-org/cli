namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module UmdGlobalOfDependency =

    [<AllowNullLiteral>]
    [<Interface>]
    type Paint =
        abstract member fill: U2<string * obj, ResizeArray<string>> with get, set
        abstract member line: string with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (fill: (string * obj), line: string) : Paint = nativeOnly
        [<ParamObject; Emit("$0")>]
        static member Create (fill: ResizeArray<string>, line: string) : Paint = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type Ops =
        abstract member setPaint: string * U3<string, string * obj, ResizeArray<string>> with get, set
        abstract member data: U2<obj, string> with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (setPaint: (string * U3<string, string * obj, ResizeArray<string>>), data: obj) : Ops = nativeOnly
        [<ParamObject; Emit("$0")>]
        static member Create (setPaint: (string * U3<string, string * obj, ResizeArray<string>>), data: string) : Ops = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
