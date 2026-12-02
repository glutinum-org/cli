module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Modes =
    abstract member fast: string with get, set
    abstract member slow: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (fast: string, slow: string) : Modes = nativeOnly

[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type Mode =
    | f
    | s

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
