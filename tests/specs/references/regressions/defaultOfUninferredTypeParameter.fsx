module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Client", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Client () : Client = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Response<'T> =
    abstract member data: 'T with get, set
    abstract member status: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (data: 'T, status: float) : Response<'T> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type ResponseDefault =
    abstract member __default: bool with get
    [<ParamObject; Emit("$0")>]
    static member Create (__default: bool) : ResponseDefault = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Result<'T, 'R> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
[<Import("Client", "REPLACE_ME_WITH_MODULE_NAME")>]
type Client =
    abstract member get<'T>: url: string -> JS.Promise<Response<'T>>
    abstract member get: url: string -> JS.Promise<Response<obj>>
    abstract member get2<'T>: url: string -> JS.Promise<Response<'T>>
    abstract member get2: url: string -> JS.Promise<Response<obj>>

type Response =
    Response<obj>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
