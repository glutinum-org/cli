module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Page =
    abstract member a: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (a: string) : Page = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type A1 =
    abstract member toA: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type Generic =
    abstract member toBe: unit -> unit

[<AllowNullLiteral>]
[<Interface>]
type M<'T> =
    abstract member extra: float with get, set

[<AllowNullLiteral>]
[<Interface>]
type E =
    abstract member expect: actual: Page -> M.OfPage
    abstract member expect<'T>: actual: 'T -> M.OfUnknown
    abstract member expect: actual: Page * flag: bool -> M.OfPage
    abstract member expect: actual: Page * flag: string -> M.OfPage
    abstract member expect<'T>: actual: 'T * flag: bool -> M.OfUnknown
    abstract member expect<'T>: actual: 'T * flag: string -> M.OfUnknown

module M =

    [<AllowNullLiteral>]
    [<Interface>]
    type OfPage =
        inherit A1
        abstract member extra: float with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type OfUnknown =
        inherit Generic
        abstract member extra: float with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
