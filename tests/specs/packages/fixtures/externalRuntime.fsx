namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Node NuGet package to your project

// You need to add Glutinum.Web NuGet package to your project

module DomLibUser =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("Panel", "dom-lib-user"); EmitConstructor>]
        static member Panel () : Panel = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type Widget =
        abstract member element: Glutinum.Web.HTMLElement with get, set
        abstract member stats: Glutinum.Node.Stats with get, set
        abstract member onClick: listener: Glutinum.Web.EventListener -> unit
        abstract member ``open``: unit -> JS.Promise<Glutinum.Web.Response>
        [<ParamObject; Emit("$0")>]
        static member Create (element: Glutinum.Web.HTMLElement, stats: Glutinum.Node.Stats, onClick: (Glutinum.Web.EventListener -> unit), ``open``: (unit -> JS.Promise<Glutinum.Web.Response>)) : Widget = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    [<Import("Panel", "dom-lib-user")>]
    type Panel =
        inherit Glutinum.Web.EventTarget
        abstract member render: unit -> unit

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
