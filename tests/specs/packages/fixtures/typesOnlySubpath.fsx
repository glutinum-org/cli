namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module TypesOnlySubpath =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("version", "types-only-subpath")>]
        static member inline version: string = nativeOnly

    module test =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Import("defineConfig", "types-only-subpath/test")>]
            static member defineConfig (config: TypesOnlySubpath.test.Exports.DefineConfig.Config) : unit = nativeOnly
            [<Import("expect", "types-only-subpath/test")>]
            static member expect (actual: obj) : TypesOnlySubpath.types.test.Expect = nativeOnly

        type Expect =
            TypesOnlySubpath.types.test.Expect

        module Exports =

            module DefineConfig =

                [<AllowNullLiteral>]
                [<Interface>]
                type Config =
                    abstract member timeout: float with get, set
                    [<ParamObject; Emit("$0")>]
                    static member Create (timeout: float) : Config = nativeOnly

    module types =

        module test =

            [<AbstractClass>]
            [<Erase>]
            type Exports =
                [<Import("expect", "types-only-subpath/test")>]
                static member expect (actual: obj) : TypesOnlySubpath.types.test.Expect = nativeOnly
                [<Import("defineConfig", "types-only-subpath/test")>]
                static member defineConfig (config: TypesOnlySubpath.types.test.Exports.DefineConfig.Config) : unit = nativeOnly
                [<ImportDefault("types-only-subpath/test")>]
                static member inline test: TypesOnlySubpath.types.test.Exports.Test.Type = nativeOnly

            [<AllowNullLiteral>]
            [<Interface>]
            type Expect =
                abstract member toBe: value: obj -> unit

            module Exports =

                module DefineConfig =

                    [<AllowNullLiteral>]
                    [<Interface>]
                    type Config =
                        abstract member timeout: float with get, set
                        [<ParamObject; Emit("$0")>]
                        static member Create (timeout: float) : Config = nativeOnly

                module Test =

                    [<AllowNullLiteral>]
                    [<Interface>]
                    type Type =
                        abstract member only: title: string -> unit
                        [<ParamObject; Emit("$0")>]
                        static member Create (only: (string -> unit)) : Type = nativeOnly

        module Exports =

            type test =
                test.Exports

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
