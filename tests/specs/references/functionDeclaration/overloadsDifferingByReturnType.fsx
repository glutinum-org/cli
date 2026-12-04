module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("resolve", "REPLACE_ME_WITH_MODULE_NAME"); AllowOverloadOnReturnType>]
    static member resolve (hostname: string, rrtype: string) : JS.Promise<ResizeArray<MxRecord>> = nativeOnly
    [<Import("resolve", "REPLACE_ME_WITH_MODULE_NAME"); AllowOverloadOnReturnType>]
    static member resolve<'Overload> (hostname: string, rrtype: string) : JS.Promise<SoaRecord> = nativeOnly
    [<Import("resolve", "REPLACE_ME_WITH_MODULE_NAME"); AllowOverloadOnReturnType>]
    static member resolve<'Overload> (hostname: string, rrtype: string) : JS.Promise<U2<ResizeArray<MxRecord>, SoaRecord>> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type MxRecord =
    abstract member exchange: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (exchange: string) : MxRecord = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type SoaRecord =
    abstract member serial: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (serial: float) : SoaRecord = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Editor =
    [<AllowOverloadOnReturnType>]
    abstract member getSelection: ?focus: bool -> MxRecord option
    [<AllowOverloadOnReturnType>]
    abstract member getSelection<'Overload>: focus: bool -> MxRecord

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
