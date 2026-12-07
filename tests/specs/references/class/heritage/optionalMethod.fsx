module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Base", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Base () : Base = nativeOnly
    [<Import("Derived", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Derived () : Derived = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Hooks =
    abstract member setup: (unit -> unit) option with get, set
    abstract member teardown: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
[<Import("Base", "REPLACE_ME_WITH_MODULE_NAME")>]
type Base =
    inherit Hooks
    abstract member setup: (unit -> unit) option with get, set
    abstract member teardown: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
[<Import("Derived", "REPLACE_ME_WITH_MODULE_NAME")>]
type Derived =
    inherit Base
    abstract member setup: unit -> unit
    abstract member extra: (float -> unit) option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
