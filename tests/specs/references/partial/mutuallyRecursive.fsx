module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type A =
    abstract member b: A.B with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (b: A.B) : A = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type B =
    abstract member a: B.A with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (a: B.A) : B = nativeOnly

module A =

    [<AllowNullLiteral>]
    [<Interface>]
    type B =
        abstract member a: A.B.Partial.A option with get, set

    module B =

        module Partial =

            [<AllowNullLiteral>]
            [<Interface>]
            type A =
                abstract member b: obj option with get, set

module B =

    [<AllowNullLiteral>]
    [<Interface>]
    type A =
        abstract member b: B.A.Partial.B option with get, set

    module A =

        module Partial =

            [<AllowNullLiteral>]
            [<Interface>]
            type B =
                abstract member a: obj option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
