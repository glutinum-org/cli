module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("C", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member C () : C = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("C", "REPLACE_ME_WITH_MODULE_NAME")>]
type C =
    abstract member on: C.On option with get, set
    abstract member union: (U2<string, float> -> unit) option with get, set
    abstract member gen: C.Gen option with get, set
    abstract member run: unit -> unit

module C =

    [<AllowNullLiteral>]
    [<Interface>]
    type On =
        [<Emit("$0($1...)")>]
        abstract member Invoke: a: string -> unit
        [<Emit("$0($1...)")>]
        abstract member Invoke: a: float -> unit

    [<AllowNullLiteral>]
    [<Interface>]
    type Gen =
        [<Emit("$0($1...)")>]
        abstract member Invoke<'T>: value: 'T -> 'T

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
