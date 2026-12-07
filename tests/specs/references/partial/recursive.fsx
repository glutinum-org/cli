module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type BrowserPage =
    abstract member extend: methods: BrowserPage.Extend.Methods -> BrowserPage

module BrowserPage =

    module Extend =

        [<AllowNullLiteral>]
        [<Interface>]
        type Methods =
            abstract member extend: (obj -> BrowserPage) option with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
