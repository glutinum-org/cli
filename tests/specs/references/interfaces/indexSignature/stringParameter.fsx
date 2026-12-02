module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type BooleanMap =
    [<EmitIndexer>]
    abstract member Item: index: string -> bool with get, set
    [<Emit("Object.fromEntries($0)")>]
    static member Create (entries: seq<string * bool>) : BooleanMap = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
