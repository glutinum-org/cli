namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module TypeofUnexportedNamespace =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("Session", "typeof-unexported-namespace")>]
        static member inline Session: TypeofUnexportedNamespace.Session = nativeOnly
        [<ImportDefault("typeof-unexported-namespace"); EmitConstructor>]
        static member MarkdownIt () : MarkdownIt = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type Token =
        abstract member content: string with get, set

    module utils_d_exports_ =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Emit("$0.escapeHtml($1...)")>]
            abstract member escapeHtml: str: string -> string

    [<AllowNullLiteral>]
    [<Interface>]
    [<ImportDefault("typeof-unexported-namespace")>]
    type MarkdownIt =
        abstract member utils: TypeofUnexportedNamespace.utils_d_exports_.Exports with get, set
        abstract member render: src: string -> string
        abstract member parse: src: string -> ResizeArray<TypeofUnexportedNamespace.Token>

    [<AllowNullLiteral>]
    [<Interface>]
    type Session =
        abstract member id: string with get, set

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
