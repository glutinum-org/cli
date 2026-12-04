module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type UnsetInline =
    abstract member unset: UnsetInline.Unset option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (?unset: UnsetInline.Unset) : UnsetInline = nativeOnly

module UnsetInline =

    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type Unset =
        | destroy
        | keep

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
