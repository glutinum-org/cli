module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("unwrap", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member unwrap (node: Node) : Node = nativeOnly
    [<Import("unwrapNull", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member unwrapNull (node: Node) : Node = nativeOnly
    [<Import("unwrapParameter", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member unwrapParameter<'T> (node: 'T) : 'T = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Node =
    abstract member kind: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (kind: float) : Node = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
