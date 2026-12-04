module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Message =
    abstract member uid: string with get, set
    abstract member nsp: string with get, set
    abstract member ``type``: string with get, set
    abstract member data: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type Publisher =
    abstract member publish: message: Publisher.Publish.Message -> unit

[<AllowNullLiteral>]
[<Interface>]
type Distributive<'T> =
    abstract member send: message: obj -> unit

[<AllowNullLiteral>]
[<Interface>]
type Sender =
    abstract member send: message: Sender.Send.Message -> unit
    abstract member name: string with get, set

module Publisher =

    module Publish =

        [<AllowNullLiteral>]
        [<Interface>]
        type Message =
            abstract member ``type``: string with get, set
            abstract member data: float with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (``type``: string, data: float) : Message = nativeOnly

module Sender =

    module Send =

        [<AllowNullLiteral>]
        [<Interface>]
        type Message =
            abstract member nsp: string with get, set
            abstract member ``type``: string with get, set
            abstract member data: float with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (nsp: string, ``type``: string, data: float) : Message = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
