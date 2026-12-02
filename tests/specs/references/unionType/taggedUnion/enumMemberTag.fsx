module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<RequireQualifiedAccess>]
type SyntaxKind =
    | ArrayBindingPattern = 206
    | ComputedPropertyName = 166

[<AllowNullLiteral>]
[<Interface>]
type ArrayBindingPattern =
    abstract member kind: SyntaxKind with get, set
    abstract member array: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (kind: SyntaxKind, array: string) : ArrayBindingPattern = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type ComputedPropertyName =
    abstract member kind: SyntaxKind with get, set
    abstract member computed: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (kind: SyntaxKind, computed: string) : ComputedPropertyName = nativeOnly

[<RequireQualifiedAccess>]
[<TypeScriptTaggedUnion("kind", CaseRules.None)>]
type DeclarationName =
    | [<CompiledValue(206)>] ArrayBindingPattern of array: string
    | [<CompiledValue(166)>] ComputedPropertyName of computed: string

    [<Emit("$0")>]
    static member op_Implicit(value: ArrayBindingPattern) : DeclarationName = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: ArrayBindingPattern) : DeclarationName = nativeOnly

    [<Emit("$0")>]
    static member op_Implicit(value: ComputedPropertyName) : DeclarationName = nativeOnly

    [<Emit("$0")>]
    static member op_ErasedCast(value: ComputedPropertyName) : DeclarationName = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
