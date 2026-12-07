module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("configure", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member configure (options: Options, color: Color) : Client = nativeOnly
    [<Import("HttpClient", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member HttpClient (options: Options) : HttpClient = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Options =
    abstract member tag: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (tag: string) : Options = nativeOnly

[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type Level =
    | debug
    | info

[<RequireQualifiedAccess>]
type Color =
    | Red = 0
    | Green = 1

[<AllowNullLiteral>]
[<Interface>]
[<Import("HttpClient", "REPLACE_ME_WITH_MODULE_NAME")>]
type HttpClient =
    abstract member level: Level with get, set
    [<Emit("import { HttpClient } from \"REPLACE_ME_WITH_MODULE_NAME\";\nHttpClient.create()")>]
    static member inline create () : Client = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Box<'T> =
    abstract member value: 'T with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (value: 'T) : Box<'T> = nativeOnly

type ClientOptions =
    Options

type LogLevel =
    Level

type Palette =
    Color

type Client =
    HttpClient

type Container<'T> =
    Box<'T>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
