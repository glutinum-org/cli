namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Node NuGet package to your project

// You need to add Glutinum.Web NuGet package to your project

module ExternalInterfaceIntersection =

    [<AllowNullLiteral>]
    [<Interface>]
    type Labelled =
        abstract member label: string with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (label: string) : Labelled = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type DrawableSVGGeometry =
        inherit Glutinum.Web.SVGGeometryElement
        [<Emit("$0.setAttribute('draw',$1...)")>]
        abstract member setAttribute_draw: value: string -> unit
        abstract member draw: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type LabelledStats =
        inherit Glutinum.Node.Stats
        inherit ExternalInterfaceIntersection.Labelled

    [<AllowNullLiteral>]
    [<Interface>]
    type LabelledError =
        inherit ExternalInterfaceIntersection.Labelled

    [<AllowNullLiteral>]
    [<Interface>]
    type LabelledNestedError =
        inherit ExternalInterfaceIntersection.Labelled

    [<AllowNullLiteral>]
    [<Interface>]
    type StatsListener =
        inherit Glutinum.Node.Stats

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
