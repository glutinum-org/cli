module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("send", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member send (payload: Exports.Send.Payload) : unit = nativeOnly
    [<Import("send", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member send<'Payload> (payload: 'Payload) : unit = nativeOnly
    [<Import("Service", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Service () : Service = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Options =
    abstract member debug: bool option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (?debug: bool) : Options = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Service", "REPLACE_ME_WITH_MODULE_NAME")>]
type Service =
    abstract member create: unit -> JS.Promise<string>
    abstract member create: bodyParams: Service.Create.BodyParams * ?options: Options -> JS.Promise<string>
    abstract member create<'BodyParams>: bodyParams: 'BodyParams * ?options: Options -> JS.Promise<string>
    abstract member create: bodyParams: FormData * ?options: Options -> JS.Promise<string>
    abstract member update: id: string * body: Service.Update.Body -> unit
    abstract member update<'Body>: id: string * body: 'Body -> unit
    abstract member plain: options: Options -> unit

module Service =

    module Create =

        [<AllowNullLiteral>]
        [<Interface>]
        type BodyParams =
            [<EmitIndexer>]
            abstract member Item: key: string -> obj with get, set
            [<Emit("Object.fromEntries($0)")>]
            static member Create (entries: seq<string * obj>) : BodyParams = nativeOnly

    module Update =

        [<AllowNullLiteral>]
        [<Interface>]
        type Body =
            [<EmitIndexer>]
            abstract member Item: key: string -> obj with get, set
            [<Emit("Object.fromEntries($0)")>]
            static member Create (entries: seq<string * obj>) : Body = nativeOnly

module Exports =

    module Send =

        [<AllowNullLiteral>]
        [<Interface>]
        type Payload =
            [<EmitIndexer>]
            abstract member Item: key: string -> obj with get, set
            [<Emit("Object.fromEntries($0)")>]
            static member Create (entries: seq<string * obj>) : Payload = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
