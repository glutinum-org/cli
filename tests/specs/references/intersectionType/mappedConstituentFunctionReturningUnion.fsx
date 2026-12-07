module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type EventName =
    | click
    | drop

[<AllowNullLiteral>]
[<Interface>]
type Handlers =
    abstract member click: (string -> U2<bool, unit>) with get, set
    abstract member drop: (string -> U2<bool, unit>) with get, set
    abstract member name: string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
