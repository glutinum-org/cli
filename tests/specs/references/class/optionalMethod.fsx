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
    abstract member opt: (unit -> unit) option with get, set
    /// <summary>
    /// Documented
    /// </summary>
    abstract member withArguments: C.WithArguments option with get, set
    abstract member run: unit -> unit

module C =

    type WithArguments =
        delegate of a: string * ?b: float -> bool

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
