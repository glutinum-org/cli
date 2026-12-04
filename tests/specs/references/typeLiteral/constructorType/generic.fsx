module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Options<'T> =
    abstract member markerClass: Options.MarkerClass<'T> option with get, set

[<AllowNullLiteral>]
[<Interface>]
type Literal<'T> =
    abstract member factory: Literal.Factory<'T> with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (factory: Literal.Factory<'T>) : Literal<'T> = nativeOnly

module Options =

    [<AllowNullLiteral>]
    [<Interface>]
    type MarkerClass<'T> =
        [<EmitConstructor>]
        abstract member Create: unit -> 'T

module Literal =

    [<AllowNullLiteral>]
    [<Interface>]
    type Factory<'T> =
        [<EmitConstructor>]
        abstract member Create: unit -> 'T

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
