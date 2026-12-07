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
    [<Emit("import { C } from \"REPLACE_ME_WITH_MODULE_NAME\";\nC.sopt($0)")>]
    static member inline sopt (a: float): string = nativeOnly
    [<Emit("import { C } from \"REPLACE_ME_WITH_MODULE_NAME\";\nC.run()")>]
    static member inline run () : unit = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
