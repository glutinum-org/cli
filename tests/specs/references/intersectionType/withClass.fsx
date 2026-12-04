module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Stream", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Stream () : Stream = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Stream", "REPLACE_ME_WITH_MODULE_NAME")>]
type Stream =
    abstract member write: chunk: string -> bool

[<AllowNullLiteral>]
[<Interface>]
type WithInterface =
    abstract member other: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (other: string) : WithInterface = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Holder =
    abstract member classAndLiteral: Holder.ClassAndLiteral with get, set
    abstract member interfaceAndInterface: Holder.InterfaceAndInterface with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (classAndLiteral: Holder.ClassAndLiteral, interfaceAndInterface: Holder.InterfaceAndInterface) : Holder = nativeOnly

module Holder =

    [<AllowNullLiteral>]
    [<Interface>]
    type ClassAndLiteral =
        abstract member write: chunk: string -> bool
        abstract member fd: int with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (write: (string -> bool), fd: int) : ClassAndLiteral = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type InterfaceAndInterface =
        abstract member other: string with get, set
        abstract member fd: int with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (other: string, fd: int) : InterfaceAndInterface = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
