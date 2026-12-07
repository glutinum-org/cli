module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Emitter =
    abstract member on: Emitter.On option with get, set
    abstract member get: Emitter.Get option with get, set
    abstract member one: (string -> unit) option with get, set

[<AllowNullLiteral>]
[<Interface>]
type Frozen =
    abstract member on: Frozen.On option with get
    abstract member get: Frozen.Get option with get
    abstract member one: (string -> unit) option with get

[<AllowNullLiteral>]
[<Interface>]
type Picked =
    abstract member on: Picked.On option with get
    abstract member get: Picked.Get option with get
    [<ParamObject; Emit("$0")>]
    static member Create (?on: Picked.On, ?get: Picked.Get) : Picked = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Omitted =
    abstract member on: Omitted.On option with get
    abstract member one: (string -> unit) option with get
    [<ParamObject; Emit("$0")>]
    static member Create (?on: Omitted.On, ?one: (string -> unit)) : Omitted = nativeOnly

module Emitter =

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

module Picked =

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

module Omitted =

    [<AllowNullLiteral>]
    [<Interface>]
    type On =
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string * listener: (unit -> unit) -> unit
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string * listener: (string -> unit) -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
