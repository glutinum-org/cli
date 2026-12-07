module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Base =
    abstract member id: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (id: string) : Base = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Derived =
    inherit Base
    abstract member value: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (id: string, value: string) : Derived = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type X =
    abstract member x: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (x: string) : X = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Y =
    abstract member y: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (y: string) : Y = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type M<'T> =
    abstract member marker: string with get, set

[<AllowNullLiteral>]
[<Interface>]
type Expect =
    abstract member check: actual: Base -> M.OfBase
    abstract member check: actual: Derived -> M.OfDerived
    abstract member check<'T>: actual: 'T -> Expect.Check.MOfUnknown

module Expect =

    module Check =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfUnknown =
            abstract member marker: string with get, set

module M =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfBase =
        inherit X
        abstract member marker: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfDerived =
        inherit X
        inherit Y
        abstract member marker: string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
