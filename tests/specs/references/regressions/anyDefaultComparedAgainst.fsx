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
type EventMap<'T> =
    [<EmitIndexer>]
    abstract member Item: key: obj -> ResizeArray<obj> with get, set

[<AllowNullLiteral>]
[<Interface>]
type IfEventMap<'Events, 'True, 'False> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type EventNames<'Events, 'EventName> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type Listener<'Events, 'EventName> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
[<Import("EventEmitter", "REPLACE_ME_WITH_MODULE_NAME")>]
type EventEmitter<'T> =
    abstract member on<'A>: eventName: string * listener: ('A -> unit) -> EventEmitter<'T>
    abstract member on<'A, 'B>: eventName: string * listener: ('A -> 'B -> unit) -> EventEmitter<'T>
    abstract member on<'A, 'B, 'C>: eventName: string * listener: ('A -> 'B -> 'C -> unit) -> EventEmitter<'T>
    abstract member on: eventName: string * listener: System.Delegate -> EventEmitter<'T>
    abstract member on<'A>: eventName: obj * listener: ('A -> unit) -> EventEmitter<'T>
    abstract member on<'A, 'B>: eventName: obj * listener: ('A -> 'B -> unit) -> EventEmitter<'T>
    abstract member on<'A, 'B, 'C>: eventName: obj * listener: ('A -> 'B -> 'C -> unit) -> EventEmitter<'T>
    abstract member on: eventName: obj * listener: System.Delegate -> EventEmitter<'T>
    abstract member emit: eventName: string * [<ParamArray>] args: obj [] -> bool
    abstract member emit: eventName: obj * [<ParamArray>] args: obj [] -> bool

type EventEmitter =
    EventEmitter<obj>

type EventNames<'Events> =
    EventNames<'Events, U2<string, obj>>

type Listener<'Events> =
    Listener<'Events, U2<string, obj>>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
