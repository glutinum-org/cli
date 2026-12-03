module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Pattern", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Pattern () : Pattern = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Pattern", "REPLACE_ME_WITH_MODULE_NAME")>]
type Pattern =
    [<Emit("import { Pattern } from \"REPLACE_ME_WITH_MODULE_NAME\";\nPattern.type{{=$0}}")>]
    static member inline ``type_``
        with get () : string =
            nativeOnly
        and set (value: string) =
            nativeOnly
    abstract member ``type``: string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
