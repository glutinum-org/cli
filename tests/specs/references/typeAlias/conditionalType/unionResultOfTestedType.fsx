module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Types NuGet package to your project
open Glutinum.Types.TypeScript

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("eachDay", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member eachDay (interval: float, options: InOptions) : ResizeArray<string> = nativeOnly
    [<Import("eachDay", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member eachDay (interval: float, options: U2<Options, InOptions> option) : U2<ResizeArray<string>, ResizeArray<Date>> = nativeOnly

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

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
