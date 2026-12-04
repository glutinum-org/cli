module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Options<'T> =
    abstract member value: 'T with get, set
    abstract member label: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (value: 'T, label: string) : Options<'T> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Base<'T> =
    abstract member opts: Base.Opts<'T> with get, set
    abstract member rest: Base.Rest<'T> with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (opts: Base.Opts<'T>, rest: Base.Rest<'T>) : Base<'T> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Config =
    abstract member opts: Config.Opts with get, set
    abstract member rest: Config.Rest with get, set
    abstract member extra: float with get, set

module Base =

    [<AllowNullLiteral>]
    [<Interface>]
    type Opts<'T> =
        abstract member value: 'T option with get, set
        abstract member label: string option with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Rest<'T> =
        abstract member value: 'T with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (value: 'T) : Rest<'T> = nativeOnly

module Config =

    [<AllowNullLiteral>]
    [<Interface>]
    type Opts =
        abstract member value: string option with get, set
        abstract member label: string option with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Rest =
        abstract member value: string with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (value: string) : Rest = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
