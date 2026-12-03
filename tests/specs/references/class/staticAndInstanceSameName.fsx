module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Pair", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Pair () : Pair = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Pair", "REPLACE_ME_WITH_MODULE_NAME")>]
type Pair =
    [<Emit("import { Pair } from \"REPLACE_ME_WITH_MODULE_NAME\";\nPair.id($0, $1)")>]
    static member inline id_ (a: string, b: string): string = nativeOnly
    abstract member id: string with get, set
    [<Emit("import { Pair } from \"REPLACE_ME_WITH_MODULE_NAME\";\nPair.create()")>]
    static member inline create_ () : Pair = nativeOnly
    abstract member create: float with get, set
    [<Emit("import { Pair } from \"REPLACE_ME_WITH_MODULE_NAME\";\nPair.count{{=$0}}")>]
    static member inline count_
        with get () : float =
            nativeOnly
        and set (value: float) =
            nativeOnly
    abstract member count: unit -> float

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
