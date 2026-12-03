module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type Events =
    | [<CompiledName("hlsMediaAttaching")>] ATTACHING

[<AllowNullLiteral>]
[<Interface>]
type Listeners =
    abstract member hlsMediaAttaching: (string -> unit) with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (hlsMediaAttaching: (string -> unit)) : Listeners = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
