module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type WithLiteral =
    inherit Overloaded
    abstract member extra: string with get, set

[<AllowNullLiteral>]
[<Interface>]
type TwoInterfaces =
    inherit Overloaded
    inherit Other

[<AllowNullLiteral>]
[<Interface>]
type ClassAndInterface =
    inherit Locator
    inherit Other

[<AllowNullLiteral>]
[<Interface>]
type ErrorAndInterface =
    abstract member timeout: float with get, set
    abstract member name: string with get, set
    abstract member message: string with get, set
    abstract member stack: string option with get, set
    abstract member cause: obj option with get, set
    abstract member other: string with get, set

[<AllowNullLiteral>]
[<Interface>]
type CallbackAndInterface =
    inherit Overloaded

[<AllowNullLiteral>]
[<Interface>]
type AliasAndInterface =
    inherit Overloaded

[<AllowNullLiteral>]
[<Interface>]
type Flattened =
    abstract member toHaveURL: url: string -> unit
    abstract member extra: string with get, set

[<AllowNullLiteral>]
[<Interface>]
type Holder =
    abstract member ``inline``: Holder.Inline with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``inline``: Holder.Inline) : Holder = nativeOnly

module Holder =

    [<AllowNullLiteral>]
    [<Interface>]
    type Inline =
        inherit Overloaded
        abstract member extra: string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
