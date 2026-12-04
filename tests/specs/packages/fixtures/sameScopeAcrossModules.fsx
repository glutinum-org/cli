namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module SameScopeAcrossModules =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("config", "same-scope-across-modules")>]
        static member inline config: SameScopeAcrossModules.Exports.Config.Type = nativeOnly

    module utils =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Import("config", "same-scope-across-modules/utils")>]
            static member inline config: SameScopeAcrossModules.utils.Exports.Config.Type = nativeOnly

        module Exports =

            module Config =

                [<AllowNullLiteral>]
                [<Interface>]
                type Type =
                    abstract member name: string with get, set
                    [<ParamObject; Emit("$0")>]
                    static member Create (name: string) : Type = nativeOnly

    module Exports =

        module Config =

            [<AllowNullLiteral>]
            [<Interface>]
            type Type =
                abstract member level: float with get, set
                [<ParamObject; Emit("$0")>]
                static member Create (level: float) : Type = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
