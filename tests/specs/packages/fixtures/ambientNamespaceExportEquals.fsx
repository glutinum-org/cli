namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

module NodeLikeNamespace =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<ImportDefault("node-like-namespace")>]
        static member inline path: obj = nativeOnly
        [<ImportAll("node-like-namespace")>]
        static member inline path_
            with get () : path_.Exports =
                nativeOnly
        [<ImportDefault("node-like-namespace"); Emit("$0.join($1...)")>]
        static member join ([<ParamArray>] paths: string []) : string = nativeOnly
        [<ImportDefault("node-like-namespace")>]
        [<Emit("$0.sep")>]
        static member inline sep: Exports.sep__.Type = nativeOnly

    module path_ =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Emit("$0.join($1...)")>]
            abstract member join: [<ParamArray>] paths: string [] -> string
            [<Emit("$0.sep")>]
            abstract member sep: NodeLikeNamespace.path_.Exports.sep.Type

        [<AllowNullLiteral>]
        [<Interface>]
        type ParsedPath =
            abstract member root: string with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (root: string) : ParsedPath = nativeOnly

        module Exports =

            module sep =

                [<RequireQualifiedAccess>]
                [<StringEnum(CaseRules.None)>]
                type Type =
                    | [<CompiledName("/")>] _SLASH_
                    | [<CompiledName("\\")>] _BACKSLASH_

    type ParsedPath =
        path_.ParsedPath

    module Exports =

        module sep__ =

            [<RequireQualifiedAccess>]
            [<StringEnum(CaseRules.None)>]
            type Type =
                | [<CompiledName("/")>] _SLASH_
                | [<CompiledName("\\")>] _BACKSLASH_

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
