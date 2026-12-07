module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Emitter =
    [<Emit("$0.on('close',$1...)")>]
    abstract member on_close: listener: (unit -> unit) -> unit
    [<Emit("$0.on('data',$1...)")>]
    abstract member on_data: listener: (string -> unit) -> unit
    abstract member get<'T>: key: string -> 'T
    abstract member emit: event: string -> bool

[<AllowNullLiteral>]
[<Interface>]
type Named =
    abstract member name: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (name: string) : Named = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Picked =
    abstract member on: Picked.Partial.On option with get, set
    abstract member get: Picked.Partial.Get option with get, set

[<AllowNullLiteral>]
[<Interface>]
type Intersected =
    abstract member on: Intersected.Partial.On option with get, set
    abstract member get: Intersected.Partial.Get option with get, set
    abstract member emit: (string -> bool) option with get, set
    abstract member name: string option with get, set

[<AllowNullLiteral>]
[<Interface>]
type Frozen =
    abstract member on: Frozen.Partial.On option with get, set
    abstract member get: Frozen.Partial.Get option with get, set
    abstract member emit: (string -> bool) option with get, set

module Picked =

    module Partial =

        [<AllowNullLiteral>]
        [<Interface>]
        type On =
            [<Emit("$0($1...)")>]
            abstract member Invoke: event: string * listener: (unit -> unit) -> unit
            [<Emit("$0($1...)")>]
            abstract member Invoke: event: string * listener: (string -> unit) -> unit

        [<AllowNullLiteral>]
        [<Interface>]
        type Get =
            [<Emit("$0($1...)")>]
            abstract member Invoke: key: string -> Emitter

module Intersected =

    module Partial =

        [<AllowNullLiteral>]
        [<Interface>]
        type On =
            [<Emit("$0($1...)")>]
            abstract member Invoke: event: string * listener: (unit -> unit) -> unit
            [<Emit("$0($1...)")>]
            abstract member Invoke: event: string * listener: (string -> unit) -> unit

        [<AllowNullLiteral>]
        [<Interface>]
        type Get =
            [<Emit("$0($1...)")>]
            abstract member Invoke<'T>: key: string -> 'T

module Frozen =

    module Partial =

        [<AllowNullLiteral>]
        [<Interface>]
        type On =
            [<Emit("$0($1...)")>]
            abstract member Invoke: event: string * listener: (unit -> unit) -> unit
            [<Emit("$0($1...)")>]
            abstract member Invoke: event: string * listener: (string -> unit) -> unit

        [<AllowNullLiteral>]
        [<Interface>]
        type Get =
            [<Emit("$0($1...)")>]
            abstract member Invoke<'T>: key: string -> 'T

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
