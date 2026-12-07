module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Store", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Store<'T> () : Store<'T> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Store", "REPLACE_ME_WITH_MODULE_NAME")>]
type Store<'T> =
    abstract member get: Store.Get option with get, set
    abstract member find: (string -> 'T) option with get, set
    abstract member on: Store.On<'T> option with get, set
    [<Emit("import { Store } from \"REPLACE_ME_WITH_MODULE_NAME\";\nStore.create($0)")>]
    static member inline create (value: 'U): 'U = nativeOnly

module Store =

    [<AllowNullLiteral>]
    [<Interface>]
    type Get =
        [<Emit("$0($1...)")>]
        abstract member Invoke<'U>: key: string -> 'U

    [<AllowNullLiteral>]
    [<Interface>]
    type On<'T> =
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string * listener: ('T -> unit) -> unit
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
