module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Callable =
    [<Emit("$0($1...)")>]
    abstract member Invoke: value: float -> string
    [<EmitIndexer>]
    abstract member Item: key: string -> obj with get, set
    abstract member url: unit -> string

[<AllowNullLiteral>]
[<Interface>]
type P =
    abstract member url: (unit -> string) option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
