module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Names =
    abstract member ``type``: Names.Type with get, set
    abstract member ``1st``: Names.``1st`` with get, set
    abstract member ``x-options``: Names.``X-options`` with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: Names.Type, ``1st``: Names.``1st``, ``x-options``: Names.``X-options``) : Names = nativeOnly

module Names =

    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type Type =
        | a
        | b

    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type ``1st`` =
        | c
        | d

    [<AllowNullLiteral>]
    [<Interface>]
    type ``X-options`` =
        abstract member debug: bool with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (debug: bool) : ``X-options`` = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
