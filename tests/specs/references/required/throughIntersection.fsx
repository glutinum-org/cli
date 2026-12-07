module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Options<'T> =
    abstract member value: 'T option with get, set
    abstract member label: string with get, set
    abstract member tag: string option with get
    abstract member reset: (unit -> unit) option with get, set

[<AllowNullLiteral>]
[<Interface>]
type Mutable<'T> =
    [<EmitIndexer>]
    abstract member Item: key: string -> obj with get, set

[<AllowNullLiteral>]
[<Interface>]
type Frozen<'T> =
    [<EmitIndexer>]
    abstract member Item: key: string -> obj with get, set

[<AllowNullLiteral>]
[<Interface>]
type Optional<'T> =
    [<EmitIndexer>]
    abstract member Item: key: string -> obj with get, set

[<AllowNullLiteral>]
[<Interface>]
type Config =
    abstract member value: string with get, set
    abstract member label: string with get, set
    abstract member tag: string with get
    abstract member reset: unit -> unit
    abstract member extra: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type MutableConfig =
    abstract member value: string option with get, set
    abstract member label: string with get, set
    abstract member tag: string option with get, set
    abstract member reset: (unit -> unit) option with get, set
    abstract member extra: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type FrozenConfig =
    abstract member value: string option with get
    abstract member label: string with get
    abstract member tag: string option with get
    abstract member reset: (unit -> unit) option with get
    abstract member extra: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type OptionalConfig =
    abstract member value: string option with get, set
    abstract member label: string option with get, set
    abstract member tag: string option with get
    abstract member reset: (unit -> unit) option with get, set
    abstract member extra: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type PartialConfig =
    abstract member value: string option with get, set
    abstract member label: string option with get, set
    abstract member tag: string option with get
    abstract member reset: (unit -> unit) option with get, set
    abstract member extra: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type ReadonlyConfig =
    abstract member value: string option with get
    abstract member label: string with get
    abstract member tag: string option with get
    abstract member reset: (unit -> unit) option with get
    abstract member extra: float with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
