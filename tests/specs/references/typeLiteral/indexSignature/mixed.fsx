module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type OptionsInline =
    abstract member users: OptionsInline.Users with get, set
    abstract member firstName: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (users: OptionsInline.Users, firstName: string) : OptionsInline = nativeOnly

module OptionsInline =

    [<AllowNullLiteral>]
    [<Interface>]
    type Users =
        abstract member country: string with get, set
        [<EmitIndexer>]
        abstract member Item: key: string -> string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
