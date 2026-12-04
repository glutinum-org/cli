module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("createWebviewPanel", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member createWebviewPanel (?options: Exports.CreateWebviewPanel.Options) : unit = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type WebviewOptions =
    abstract member enableScripts: bool option with get
    [<ParamObject; Emit("$0")>]
    static member Create (?enableScripts: bool) : WebviewOptions = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type WebviewPanelOptions =
    abstract member enableFindWidget: bool option with get
    [<ParamObject; Emit("$0")>]
    static member Create (?enableFindWidget: bool) : WebviewPanelOptions = nativeOnly

module Exports =

    module CreateWebviewPanel =

        [<AllowNullLiteral>]
        [<Interface>]
        type Options =
            abstract member enableFindWidget: bool option with get
            abstract member enableScripts: bool option with get
            [<ParamObject; Emit("$0")>]
            static member Create (?enableFindWidget: bool, ?enableScripts: bool) : Options = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
