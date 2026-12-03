namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module GlobalInterfaceInTwoFiles =

    [<AllowNullLiteral>]
    [<Interface>]
    type Box<'C> =
        inherit GlobalInterfaceInTwoFiles.Mixins.Box<'C>
        abstract member size: float with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (interactive: bool, children: ResizeArray<'C>, size: float) : Box<'C> = nativeOnly

    module Mixins =

        [<AllowNullLiteral>]
        [<Interface>]
        type Box<'C> =
            inherit GlobalInterfaceInTwoFiles.events.Federated
            inherit GlobalInterfaceInTwoFiles.scene.Helper<'C>
            [<ParamObject; Emit("$0")>]
            static member Create (interactive: bool, children: ResizeArray<'C>) : Box<'C> = nativeOnly

        type Box =
            Box<GlobalInterfaceInTwoFiles.scene.Child>

    module events =

        [<AllowNullLiteral>]
        [<Interface>]
        type Federated =
            abstract member interactive: bool with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (interactive: bool) : Federated = nativeOnly

    module scene =

        [<AllowNullLiteral>]
        [<Interface>]
        type Child =
            abstract member name: string with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (name: string) : Child = nativeOnly

        [<AllowNullLiteral>]
        [<Interface>]
        type Helper<'C> =
            abstract member children: ResizeArray<'C> with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (children: ResizeArray<'C>) : Helper<'C> = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
