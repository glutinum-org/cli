module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("ReadStream", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member ReadStream () : ReadStream = nativeOnly
    [<ImportAll("REPLACE_ME_WITH_MODULE_NAME")>]
    static member inline stream
        with get () : stream_.Exports =
            nativeOnly

module stream_ =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Emit("new $0.Readable($1...)")>]
        abstract member Readable: unit -> Readable

    [<AllowNullLiteral>]
    [<Interface>]
    type Readable =
        abstract member close: ?callback: (string option -> unit) -> unit
        abstract member wrap: stream: string -> Readable

[<AllowNullLiteral>]
[<Interface>]
[<Import("ReadStream", "REPLACE_ME_WITH_MODULE_NAME")>]
type ReadStream =
    abstract member close: ?callback: (float option -> unit) -> unit
    abstract member bytesRead: float with get, set
    abstract member wrap: stream: string -> ReadStream

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
