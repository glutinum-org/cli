module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

type Callback<'Param, 'AtomType> =
    Callback.Event<'Param, 'AtomType> -> unit

module Callback =

    [<AllowNullLiteral>]
    [<Interface>]
    type Event<'Param, 'AtomType> =
        abstract member ``type``: Callback.Event.Type with get, set
        abstract member param: 'Param with get, set
        abstract member atom: 'AtomType with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (``type``: Callback.Event.Type, param: 'Param, atom: 'AtomType) : Event<'Param, 'AtomType> = nativeOnly

    module Event =

        [<RequireQualifiedAccess>]
        [<StringEnum(CaseRules.None)>]
        type Type =
            | CREATE
            | REMOVE

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
