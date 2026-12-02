module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Map", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Map () : Map = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Events =
    abstract member load: string with get, set
    abstract member zoom: float with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (load: string, zoom: float) : Events = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Map", "REPLACE_ME_WITH_MODULE_NAME")>]
type Map =
    abstract member once: unit -> JS.Promise<Map.once>
    abstract member once: ``type``: Map.once.``type_1`` -> Map

module Map =

    [<AllowNullLiteral>]
    [<Interface>]
    type once =
        abstract member ``type``: Map.once.``type`` with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (``type``: Map.once.``type``) : once = nativeOnly

    module once =

        [<RequireQualifiedAccess>]
        [<StringEnum(CaseRules.None)>]
        type ``type`` =
            | a
            | b

        [<RequireQualifiedAccess>]
        [<StringEnum(CaseRules.None)>]
        type ``type_1`` =
            | load
            | zoom

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
