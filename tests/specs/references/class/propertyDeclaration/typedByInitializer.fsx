module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Codes", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Codes () : Codes = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Codes", "REPLACE_ME_WITH_MODULE_NAME")>]
type Codes =
    [<Emit("import { Codes } from \"REPLACE_ME_WITH_MODULE_NAME\";\nCodes.NETWORK{{=$0}}")>]
    static member inline NETWORK
        with get () : string =
            nativeOnly
    [<Emit("import { Codes } from \"REPLACE_ME_WITH_MODULE_NAME\";\nCodes.RETRIES{{=$0}}")>]
    static member inline RETRIES
        with get () : float =
            nativeOnly
    abstract member kind: string with get

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
