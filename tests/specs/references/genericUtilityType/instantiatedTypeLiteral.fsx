module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Pair<'C, 'S> =
    abstract member client: 'C with get, set
    abstract member server: 'S with get, set
    abstract member swap: unit -> Pair<'S, 'C>
    [<ParamObject; Emit("$0")>]
    static member Create (client: 'C, server: 'S, swap: (unit -> Pair<'S, 'C>)) : Pair<'C, 'S> = nativeOnly

type StringNumber =
    Pair<string, float>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
