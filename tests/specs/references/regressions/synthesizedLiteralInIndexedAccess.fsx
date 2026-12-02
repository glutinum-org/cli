module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("parse", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member parse<'Schema> (schema: 'Schema) : int = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type StandardSchemaV1 =
    abstract member ``~standard``: StandardSchemaV1.``~standard`` with get
    [<ParamObject; Emit("$0")>]
    static member Create (``~standard``: StandardSchemaV1.``~standard``) : StandardSchemaV1 = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type InferVersion<'Schema> =
    interface end

module StandardSchemaV1 =

    [<AllowNullLiteral>]
    [<Interface>]
    type ``~standard`` =
        abstract member version: int with get
        abstract member vendor: string with get
        [<ParamObject; Emit("$0")>]
        static member Create (version: int, vendor: string) : ``~standard`` = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
