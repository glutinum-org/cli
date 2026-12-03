namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module Quill =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<ImportDefault("quill"); EmitConstructor>]
        static member Quill (container: string) : Quill = nativeOnly

    type Quill =
        Quill.core.quill.Quill

    module core =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<ImportDefault("quill/core.js"); EmitConstructor>]
            static member Quill (container: string) : Quill = nativeOnly

        type Quill =
            Quill.core.quill.Quill

        module quill =

            [<AbstractClass>]
            [<Erase>]
            type Exports =
                [<ImportDefault("quill/core/quill.js"); EmitConstructor>]
                static member Quill (container: string) : Quill = nativeOnly

            [<AllowNullLiteral>]
            [<Interface>]
            [<ImportDefault("quill/core/quill.js")>]
            type Quill =
                abstract member getText: unit -> string

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
