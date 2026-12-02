module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type DataTypeMap =
    abstract member ``void``: string with get, set
    abstract member i8: string with get, set
    abstract member u64: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``void``: string, i8: string, u64: string) : DataTypeMap = nativeOnly

[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type DataType =
    | ``void``
    | i8
    | u64

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
