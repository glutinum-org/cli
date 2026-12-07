module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Store<'T> =
    abstract member get: key: string -> 'T
    [<Emit("$0.on('set',$1...)")>]
    abstract member on_set: listener: ('T -> unit) -> unit
    [<Emit("$0.on('clear',$1...)")>]
    abstract member on_clear: listener: (unit -> unit) -> unit
    abstract member map<'U>: mapper: ('T -> 'U) -> 'U

[<AllowNullLiteral>]
[<Interface>]
type OfString =
    abstract member get: (string -> string) option with get, set
    abstract member on: OfString.Partial.On option with get, set
    abstract member map: OfString.Partial.Map option with get, set

[<AllowNullLiteral>]
[<Interface>]
type Generic<'T> =
    abstract member get: (string -> 'T) option with get, set
    abstract member on: Generic.Partial.On<'T> option with get, set
    abstract member map: Generic.Partial.Map<'T> option with get, set

[<AllowNullLiteral>]
[<Interface>]
type Extended =
    abstract member name: string with get, set
    abstract member get: (string -> obj) option with get, set
    abstract member on: Extended.Store.On<obj> option with get, set
    abstract member map: Extended.Store.Map<obj> option with get, set

module OfString =

    module Partial =

        [<AllowNullLiteral>]
        [<Interface>]
        type On =
            [<Emit("$0($1...)")>]
            abstract member Invoke: event: string * listener: (string -> unit) -> unit
            [<Emit("$0($1...)")>]
            abstract member Invoke: event: string * listener: (unit -> unit) -> unit

        [<AllowNullLiteral>]
        [<Interface>]
        type Map =
            [<Emit("$0($1...)")>]
            abstract member Invoke<'U>: mapper: (string -> 'U) -> 'U

module Generic =

    module Partial =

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

module Extended =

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

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
