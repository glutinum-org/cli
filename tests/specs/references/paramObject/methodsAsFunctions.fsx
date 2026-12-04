module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type View =
    abstract member dom: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (dom: string) : View = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Tooltip =
    abstract member pos: float with get, set
    abstract member create: view: View -> View
    abstract member above: bool option with get, set
    abstract member mount: Tooltip.Mount option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (pos: float, create: (View -> View), ?above: bool, ?mount: Tooltip.Mount) : Tooltip = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type StreamParser<'State> =
    abstract member name: string option with get, set
    abstract member token: stream: string * state: 'State -> string option
    abstract member startState: (float -> 'State) option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (token: StreamParser.Token<'State>, ?name: string, ?startState: (float -> 'State)) : StreamParser<'State> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Chain =
    abstract member size: float with get, set
    abstract member add: value: string -> Chain

module Tooltip =

    type Mount =
        delegate of view: View * pos: float -> unit

module StreamParser =

    type Token<'State> =
        delegate of stream: string * state: 'State -> string option

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
