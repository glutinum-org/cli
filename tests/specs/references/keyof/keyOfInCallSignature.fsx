module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type ContextVariableMap =
    abstract member metric: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (metric: string) : ContextVariableMap = nativeOnly

module ContextVariableMap =

    [<AllowNullLiteral>]
    [<Interface>]
    type Key<'V> =
        interface end

    [<AbstractClass>]
    [<Erase>]
    type Keys =
        [<Emit("\"metric\"")>]
        static member inline metric: Key<string> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Get =
    [<Emit("$0($1...)")>]
    abstract member Invoke<'Key>: key: 'Key -> obj

[<AllowNullLiteral>]
[<Interface>]
type Ctx =
    abstract member get<'Key>: key: ContextVariableMap.Key<'Key> -> 'Key
    [<ParamObject; Emit("$0")>]
    static member Create (get: Get) : Ctx = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
