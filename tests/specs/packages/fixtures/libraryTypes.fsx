namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Types NuGet package to your project
open Glutinum.Types.TypeScript

module LibraryTypes =

    [<AllowNullLiteral>]
    [<Interface>]
    type Node<'T> =
        abstract member context: 'T with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (context: 'T) : Node<'T> = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type Connections<'T> =
        abstract member outputs: JS.Set<LibraryTypes.Node<'T>> with get
        abstract member byName: JS.Map<string, LibraryTypes.Node<'T>> with get
        abstract member weak: JS.WeakMap<obj, float> with get
        abstract member buffer: JS.ArrayBuffer with get
        abstract member view: JS.DataView with get
        abstract member readonlyMap: ReadonlyMap<string, float> with get
        abstract member pending: PromiseLike<float> with get
        abstract member key: PropertyKey with get

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
