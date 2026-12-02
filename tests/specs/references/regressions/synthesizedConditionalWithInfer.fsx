module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type ProvidedActor =
    abstract member src: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (src: string) : ProvidedActor = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Spawner<'TActor> =
    interface end

[<AllowNullLiteral>]
[<Interface>]
type AssignArgs<'TActor> =
    abstract member spawn: (obj -> obj) with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
