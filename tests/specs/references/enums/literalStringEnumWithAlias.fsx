module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type ScriptTarget =
    | [<CompiledName("es2025")>] ES2025
    | [<CompiledName("esnext")>] ESNext
    static member inline Latest: ScriptTarget = ScriptTarget.ESNext
    static member inline LatestStandard: ScriptTarget = ScriptTarget.ES2025

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
