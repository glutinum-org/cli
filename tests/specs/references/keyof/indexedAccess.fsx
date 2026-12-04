module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("get", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member get<'T, 'K> (config: 'T, key: 'K) : unit = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Config =
    abstract member options: Config.Options with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (options: Config.Options) : Config = nativeOnly

module Config =

    [<AllowNullLiteral>]
    [<Interface>]
    type Options =
        abstract member strict: bool with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (strict: bool) : Options = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
