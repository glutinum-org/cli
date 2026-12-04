module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Animal =
    abstract member name: Animal.Name with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (name: Animal.Name) : Animal = nativeOnly

module Animal =

    [<AllowNullLiteral>]
    [<Interface>]
    type Name =
        abstract member text: string with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (text: string) : Name = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
