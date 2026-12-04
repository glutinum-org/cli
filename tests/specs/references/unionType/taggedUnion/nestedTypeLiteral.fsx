module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<RequireQualifiedAccess>]
[<TypeScriptTaggedUnion("kind", CaseRules.None)>]
type Geometry =
    | point of at: Geometry.Cases.point.At
    | line of from: Geometry.Cases.line.From * ``to``: Geometry.Cases.line.To

module Geometry =

    module Cases =

        module point =

            [<AllowNullLiteral>]
            [<Interface>]
            type At =
                abstract member x: float with get, set
                abstract member y: float with get, set
                [<ParamObject; Emit("$0")>]
                static member Create (x: float, y: float) : At = nativeOnly

        module line =

            [<AllowNullLiteral>]
            [<Interface>]
            type From =
                abstract member x: float with get, set
                [<ParamObject; Emit("$0")>]
                static member Create (x: float) : From = nativeOnly

            [<AllowNullLiteral>]
            [<Interface>]
            type To =
                abstract member x: float with get, set
                [<ParamObject; Emit("$0")>]
                static member Create (x: float) : To = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
