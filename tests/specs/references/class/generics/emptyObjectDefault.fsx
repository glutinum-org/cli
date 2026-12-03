module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("TracingChannel", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member TracingChannel<'StoreType, 'ContextType> () : TracingChannel<'StoreType, 'ContextType> = nativeOnly
    [<Import("Named", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Named<'Options> () : Named<'Options> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Collection<'StoreType, 'ContextType> =
    abstract member start: 'StoreType with get, set
    abstract member context: 'ContextType with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (start: 'StoreType, context: 'ContextType) : Collection<'StoreType, 'ContextType> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("TracingChannel", "REPLACE_ME_WITH_MODULE_NAME")>]
type TracingChannel<'StoreType, 'ContextType> =
    inherit Collection<'StoreType, 'ContextType>
    abstract member start: 'StoreType with get, set
    abstract member context: 'ContextType with get, set

type TracingChannel<'StoreType> =
    TracingChannel<'StoreType, obj>

type TracingChannel =
    TracingChannel<obj, obj>

[<AllowNullLiteral>]
[<Interface>]
[<Import("Named", "REPLACE_ME_WITH_MODULE_NAME")>]
type Named<'Options> =
    abstract member options: 'Options with get, set

type Named =
    Named<Named.Options>

type Collection<'StoreType> =
    Collection<'StoreType, 'StoreType>

type Collection =
    Collection<obj, obj>

module Named =

    [<AllowNullLiteral>]
    [<Interface>]
    type Options =
        abstract member verbose: bool with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (verbose: bool) : Options = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
