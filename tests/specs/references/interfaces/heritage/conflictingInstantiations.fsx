module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Schema<'Output> =
    abstract member parse: data: obj -> 'Output

[<AllowNullLiteral>]
[<Interface>]
type StringSchema<'Input> =
    inherit Schema<'Input>
    abstract member minLength: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type MiniType<'T> =
    inherit Schema<'T>
    abstract member check: value: 'T -> bool

[<AllowNullLiteral>]
[<Interface>]
type MiniString<'T> =
    inherit MiniType<'T>
    abstract member trim: unit -> MiniString<'T>
    abstract member minLength: float with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
