namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module ModuleHeritage =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("api", "module-heritage")>]
        static member inline api: ModuleHeritage.Api = nativeOnly

    type HelpersType =
        ModuleHeritage.helpers.Exports

    [<AllowNullLiteral>]
    [<Interface>]
    type Api =
        abstract member html: ?options: string -> string
        abstract member text: unit -> string
        abstract member version: string with get
        [<Emit("$0($1...)")>]
        abstract member Invoke: selector: string -> string
        abstract member root: unit -> string

    module helpers =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Import("html", "module-heritage/helpers.js")>]
            static member html (?options: string) : string = nativeOnly
            [<Import("text", "module-heritage/helpers.js")>]
            static member text () : string = nativeOnly
            [<Import("version", "module-heritage/helpers.js")>]
            static member inline version: string = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
