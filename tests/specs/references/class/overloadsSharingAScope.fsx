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
    abstract member once: unit -> JS.Promise<Map.Once>
    abstract member once: ``type``: Map.Once.Type_1 -> Map

module Map =

    [<AllowNullLiteral>]
    [<Interface>]
    type Once =
        abstract member ``type``: Map.Once.Type with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (``type``: Map.Once.Type) : Once = nativeOnly

    module Once =

        [<RequireQualifiedAccess>]
        [<StringEnum(CaseRules.None)>]
        type Type =
            | a
            | b

        [<RequireQualifiedAccess>]
        [<StringEnum(CaseRules.None)>]
        type Type_1 =
            | load
            | zoom

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
