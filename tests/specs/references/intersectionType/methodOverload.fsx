module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type ScreenshotOptions =
    abstract member base64: bool option with get, set
    abstract member save: bool option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (?base64: bool, ?save: bool) : ScreenshotOptions = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type BrowserPage =
    abstract member screenshot: options: BrowserPage.Screenshot.Options -> string
    abstract member screenshot: options: BrowserPage.Screenshot.Options_1 -> float

module BrowserPage =

    module Screenshot =

        [<AllowNullLiteral>]
        [<Interface>]
        type Options =
            abstract member base64: bool option with get, set
            abstract member save: bool with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (save: bool, ?base64: bool) : Options = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Options_1 =
            abstract member save: bool option with get, set
            abstract member base64: bool with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (base64: bool, ?save: bool) : Options_1 = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
