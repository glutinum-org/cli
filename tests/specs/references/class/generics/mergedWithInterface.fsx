module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("EventEmitter", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member EventEmitter<'T> () : EventEmitter<'T> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type EventMap =
    [<EmitIndexer>]
    abstract member Item: key: string -> ResizeArray<obj> with get, set
    [<Emit("Object.fromEntries($0)")>]
    static member Create (entries: seq<string * ResizeArray<obj>>) : EventMap = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("EventEmitter", "REPLACE_ME_WITH_MODULE_NAME")>]
type EventEmitter<'T> =
    abstract member on: event: string -> EventEmitter<'T>
    abstract member emit: event: string -> bool

type EventEmitter =
    EventEmitter<EventMap>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
