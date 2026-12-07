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
    abstract member expect: actual: Page -> E.Expect.MOfPage
    abstract member expect<'T>: actual: 'T -> E.Expect.MOfUnknown
    abstract member expect: actual: Page * flag: bool -> E.Expect.MOfPage
    abstract member expect: actual: Page * flag: string -> E.Expect.MOfPage
    abstract member expect<'T>: actual: 'T * flag: bool -> E.Expect.MOfUnknown
    abstract member expect<'T>: actual: 'T * flag: string -> E.Expect.MOfUnknown

module E =

    module Expect =

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfPage =
            inherit A1
            abstract member extra: float with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type MOfUnknown =
            inherit Generic
            abstract member extra: float with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
