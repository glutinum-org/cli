module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("BaseError", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member BaseError () : BaseError = nativeOnly
    [<Import("ClaimFailed", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member ClaimFailed () : ClaimFailed = nativeOnly
    [<Import("DatabaseError", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member DatabaseError () : DatabaseError = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Failure =
    abstract member claim: string with get, set
    abstract member reason: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (claim: string, reason: string) : Failure = nativeOnly

[<AllowNullLiteral>]
[<AbstractClass>]
[<Import("BaseError", "REPLACE_ME_WITH_MODULE_NAME")>]
type BaseError =
    inherit Exception
    abstract member code: string with get, set

[<AllowNullLiteral>]
[<AbstractClass>]
[<Import("ClaimFailed", "REPLACE_ME_WITH_MODULE_NAME")>]
type ClaimFailed =
    inherit BaseError
    abstract member claim: string with get, set
    abstract member reason: string with get, set

[<AllowNullLiteral>]
[<AbstractClass>]
[<Import("DatabaseError", "REPLACE_ME_WITH_MODULE_NAME")>]
type DatabaseError =
    inherit Exception
    abstract member claim: string with get, set
    abstract member reason: string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
