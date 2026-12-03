module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("bind", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member bind (dispatch: Dispatch) : unit = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Action<'T> =
    abstract member ``type``: 'T with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: 'T) : Action<'T> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type UnknownAction =
    [<EmitIndexer>]
    abstract member Item: extraProps: string -> obj with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: string) : UnknownAction = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Dispatch<'A> =
    [<Emit("$0($1...)")>]
    abstract member Invoke<'T>: action: 'T * [<ParamArray>] extraArgs: obj [] -> 'T

[<AllowNullLiteral>]
[<Interface>]
type Api<'D> =
    abstract member dispatch: 'D with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (dispatch: 'D) : Api<'D> = nativeOnly

type Action =
    Action<string>

type Dispatch =
    Dispatch<UnknownAction>

type Api =
    Api<Dispatch>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
