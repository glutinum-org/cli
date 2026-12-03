module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("register", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member register (ctor: AxiosError.Constructor) : unit = nativeOnly
    [<Import("make", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline make: Exports.make__.Type = nativeOnly
    [<Import("AxiosError", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member AxiosError (?message: string, ?code: string) : AxiosError = nativeOnly
    [<Import("Box", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Box<'T> (value: 'T) : Box<'T> = nativeOnly

[<AllowNullLiteral>]
[<AbstractClass>]
[<Import("AxiosError", "REPLACE_ME_WITH_MODULE_NAME")>]
type AxiosError =
    inherit Exception
    [<Emit("import { AxiosError } from \"REPLACE_ME_WITH_MODULE_NAME\";\nAxiosError.ERR_NETWORK{{=$0}}")>]
    static member inline ERR_NETWORK
        with get () : string =
            nativeOnly
    [<Emit("import { AxiosError } from \"REPLACE_ME_WITH_MODULE_NAME\";\nAxiosError.from($0)")>]
    static member inline from (error: Exception): AxiosError = nativeOnly
    abstract member code: string option with get, set

[<AllowNullLiteral>]
[<Interface>]
[<Import("Box", "REPLACE_ME_WITH_MODULE_NAME")>]
type Box<'T> =
    abstract member value: 'T with get, set
    [<Emit("import { Box } from \"REPLACE_ME_WITH_MODULE_NAME\";\nBox.of($0)")>]
    static member inline ``of`` (v: 'U): Box<'U> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type AxiosStatic =
    abstract member AxiosError: AxiosError.Constructor with get, set
    abstract member Box: Box.Constructor with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (AxiosError: AxiosError.Constructor, Box: Box.Constructor) : AxiosStatic = nativeOnly

module AxiosError =

    [<AllowNullLiteral>]
    [<Interface>]
    type Constructor =
        [<EmitConstructor>]
        abstract member Create: ?message: string * ?code: string -> AxiosError
        abstract member ERR_NETWORK: string with get
        abstract member from: error: Exception -> AxiosError

module Box =

    [<AllowNullLiteral>]
    [<Interface>]
    type Constructor =
        [<EmitConstructor>]
        abstract member Create<'T>: value: 'T -> Box<'T>
        abstract member ``of``<'U>: v: 'U -> Box<'U>

module Exports =

    module make__ =

        [<AllowNullLiteral>]
        [<Interface>]
        type Type =
            [<EmitConstructor>]
            abstract member Create: x: float -> AxiosError

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
