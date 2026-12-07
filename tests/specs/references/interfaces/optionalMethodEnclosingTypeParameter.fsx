module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Store<'T> =
    abstract member get: (string -> 'T) option with get, set
    abstract member on: Store.On<'T> option with get, set
    abstract member map: Store.Map<'T> option with get, set
    abstract member plain: Store.Plain option with get, set

module Store =

    [<AllowNullLiteral>]
    [<Interface>]
    type On<'T> =
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string * listener: ('T -> unit) -> unit
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string * listener: (unit -> unit) -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type Map<'T> =
        [<Emit("$0($1...)")>]
        abstract member Invoke<'U>: mapper: ('T -> 'U) -> 'U

    [<AllowNullLiteral>]
    [<Interface>]
    type Plain =
        [<Emit("$0($1...)")>]
        abstract member Invoke<'U>: value: 'U -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
