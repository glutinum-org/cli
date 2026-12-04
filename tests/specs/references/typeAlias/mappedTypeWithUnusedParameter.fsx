module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("handlers", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member handlers (handlers: Handlers<obj>) : unit = nativeOnly
    [<Import("observers", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member observers (observers: Handlers<obj>) : unit = nativeOnly
    [<Import("View", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member View () : View = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type EventMap =
    abstract member click: MouseEvent with get, set
    abstract member keydown: KeyboardEvent with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (click: MouseEvent, keydown: KeyboardEvent) : EventMap = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("View", "REPLACE_ME_WITH_MODULE_NAME")>]
type View =
    abstract member x: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type Handlers<'This> =
    abstract member click: Handlers.Click option with get, set
    abstract member keydown: Handlers.Keydown option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (?click: Handlers.Click, ?keydown: Handlers.Keydown) : Handlers<'This> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type PluginSpec<'V> =
    abstract member eventHandlers: Handlers<'V> option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (?eventHandlers: Handlers<'V>) : PluginSpec<'V> = nativeOnly

module Handlers =

    type Click =
        delegate of event: MouseEvent * view: View -> U2<bool, unit>

    type Keydown =
        delegate of event: KeyboardEvent * view: View -> U2<bool, unit>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
