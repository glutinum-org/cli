module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member url: unit -> string

[<AllowNullLiteral>]
[<Interface>]
type Callable<'T> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type Boxes =
    abstract member call: value: Page -> Boxes.Call.CallableOfPage
    abstract member call<'T>: value: 'T -> Boxes.Call.CallableOfUnknown

module Boxes =

    module Call =

        [<AllowNullLiteral>]
        [<Interface>]
        type CallableOfPage =
            abstract member a: string with get, set
            [<Emit("$0($1...)")>]
            abstract member Invoke: x: float -> unit

        [<AllowNullLiteral>]
        [<Interface>]
        type CallableOfUnknown =
            abstract member b: string with get, set
            [<EmitIndexer>]
            abstract member Item: key: string -> obj with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
