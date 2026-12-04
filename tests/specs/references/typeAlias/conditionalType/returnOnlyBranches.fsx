module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Types NuGet package to your project
open Glutinum.Types.TypeScript

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("eachDay", "REPLACE_ME_WITH_MODULE_NAME"); AllowOverloadOnReturnType>]
    static member eachDay (interval: float, ?options: U2<Options, InOptions>) : obj = nativeOnly
    [<Import("eachDay", "REPLACE_ME_WITH_MODULE_NAME"); AllowOverloadOnReturnType>]
    static member eachDay<'Overload> (interval: float, ?options: U2<Options, InOptions>) : ResizeArray<string> = nativeOnly
    [<Import("eachDay", "REPLACE_ME_WITH_MODULE_NAME"); AllowOverloadOnReturnType>]
    static member eachDay<'Overload> (interval: float, ?options: U2<Options, InOptions>) : ResizeArray<Date> = nativeOnly
    [<Import("parse", "REPLACE_ME_WITH_MODULE_NAME"); AllowOverloadOnReturnType>]
    static member parse (text: string, ?raw: bool) : obj = nativeOnly
    [<Import("parse", "REPLACE_ME_WITH_MODULE_NAME"); AllowOverloadOnReturnType>]
    static member parse<'Overload> (text: string, ?raw: bool) : string = nativeOnly
    [<Import("parse", "REPLACE_ME_WITH_MODULE_NAME"); AllowOverloadOnReturnType>]
    static member parse<'Overload> (text: string, ?raw: bool) : float = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type InOptions =
    abstract member ``in``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``in``: string) : InOptions = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Options =
    abstract member silent: bool option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (?silent: bool) : Options = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Result<'O> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type Store =
    abstract member first<'O>: ?options: 'O -> obj
    [<AllowOverloadOnReturnType>]
    abstract member first: ?options: Options -> obj
    [<AllowOverloadOnReturnType>]
    abstract member first<'Overload>: ?options: Options -> Date
    abstract member first: unit -> obj

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
