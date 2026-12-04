module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("lex", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member lex (src: string) : Exports.Lex = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type BlockquoteToken =
    abstract member ``type``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: string) : BlockquoteToken = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type CodespanToken =
    abstract member ``type``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: string) : CodespanToken = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type DefinitionToken =
    abstract member ``type``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: string) : DefinitionToken = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type EmphasisToken =
    abstract member ``type``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: string) : EmphasisToken = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type HeadingToken =
    abstract member ``type``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: string) : HeadingToken = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type ParagraphToken =
    abstract member ``type``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: string) : ParagraphToken = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type StrongToken =
    abstract member ``type``: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (``type``: string) : StrongToken = nativeOnly

type Lexed =
    Lexed.ReturnType

module Lexed =

    [<RequireQualifiedAccess>]
    [<TypeScriptTaggedUnion("type", CaseRules.None)>]
    type ReturnType =
        | blockquote
        | codespan
        | def
        | em
        | heading
        | paragraph
        | strong

        [<Emit("$0")>]
        static member op_Implicit(value: BlockquoteToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: BlockquoteToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: CodespanToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: CodespanToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: DefinitionToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: DefinitionToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: EmphasisToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: EmphasisToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: HeadingToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: HeadingToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: ParagraphToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: ParagraphToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: StrongToken) : ReturnType = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: StrongToken) : ReturnType = nativeOnly

module Exports =

    [<RequireQualifiedAccess>]
    [<TypeScriptTaggedUnion("type", CaseRules.None)>]
    type Lex =
        | blockquote
        | codespan
        | def
        | em
        | heading
        | paragraph
        | strong

        [<Emit("$0")>]
        static member op_Implicit(value: BlockquoteToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: BlockquoteToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: CodespanToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: CodespanToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: DefinitionToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: DefinitionToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: EmphasisToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: EmphasisToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: HeadingToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: HeadingToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: ParagraphToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: ParagraphToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_Implicit(value: StrongToken) : Lex = nativeOnly

        [<Emit("$0")>]
        static member op_ErasedCast(value: StrongToken) : Lex = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
