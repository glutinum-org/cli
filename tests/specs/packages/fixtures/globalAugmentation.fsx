namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module NodeLike =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Global("Buffer")>]
        static member inline Buffer: NodeLike.BufferConstructor = nativeOnly
        [<Global("process")>]
        static member inline ``process``: NodeLike.NodeJS.Process = nativeOnly
        [<Global("queueMicrotask")>]
        static member queueMicrotask (callback: (unit -> unit)) : unit = nativeOnly

    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type BufferEncoding =
        | utf8
        | hex

    [<AllowNullLiteral>]
    [<Interface>]
    type BufferConstructor =
        abstract member from: data: string * ?encoding: NodeLike.BufferEncoding -> NodeLike.Buffer

    [<AllowNullLiteral>]
    [<Interface>]
    type Buffer =
        abstract member toString: ?encoding: NodeLike.BufferEncoding -> string

    type ImplicitBlob =
        string

    module NodeJS =

        [<AllowNullLiteral>]
        [<Interface>]
        type Process =
            abstract member cwd: unit -> string
            abstract member platform: string with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (cwd: (unit -> string), platform: string) : Process = nativeOnly

    module buffer =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Import("isUtf8", "node:buffer")>]
            static member isUtf8 (input: NodeLike.Buffer) : bool = nativeOnly

        type ImplicitArrayBuffer =
            JS.ArrayBuffer

    module fs =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Import("readFileSync", "fs")>]
            static member readFileSync (path: string, encoding: NodeLike.BufferEncoding) : string = nativeOnly
            [<Import("readFileSync", "fs")>]
            static member readFileSync (path: string) : NodeLike.Buffer = nativeOnly
            [<Import("cwd", "fs")>]
            static member cwd () : NodeLike.NodeJS.Process = nativeOnly

    module Exports =

        type buffer =
            buffer.Exports

        type fs =
            fs.Exports

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
