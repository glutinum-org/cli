module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type EventsMap =
    [<EmitIndexer>]
    abstract member Item: event: string -> obj with get, set
    [<Emit("Object.fromEntries($0)")>]
    static member Create (entries: seq<string * obj>) : EventsMap = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type EventNames<'Map> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type EventParams<'Map, 'Ev> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type Emitter<'M> =
    abstract member emit<'Ev>: ev: 'Ev * [<ParamArray>] args: obj [] -> Emitter<'M>
    abstract member log: [<ParamArray>] items: string [] -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
