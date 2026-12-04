module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type KeyFormat =
    | pem
    | der
    | jwk

[<AllowNullLiteral>]
[<Interface>]
type BasePrivateKeyEncodingOptions<'T> =
    abstract member format: 'T with get, set
    abstract member cipher: string option with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (format: 'T, ?cipher: string) : BasePrivateKeyEncodingOptions<'T> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type RSAKeyPairOptions<'PubF, 'PrivF> =
    abstract member modulusLength: float with get, set
    abstract member privateKeyEncoding: RSAKeyPairOptions.PrivateKeyEncoding<'PrivF> with get, set

module RSAKeyPairOptions =

    [<AllowNullLiteral>]
    [<Interface>]
    type PrivateKeyEncoding<'PrivF> =
        abstract member format: 'PrivF with get, set
        abstract member cipher: string option with get, set
        abstract member ``type``: RSAKeyPairOptions.PrivateKeyEncoding.Type with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (format: 'PrivF, ``type``: RSAKeyPairOptions.PrivateKeyEncoding.Type, ?cipher: string) : PrivateKeyEncoding<'PrivF> = nativeOnly

    module PrivateKeyEncoding =

        [<RequireQualifiedAccess>]
        [<StringEnum(CaseRules.None)>]
        type Type =
            | pkcs1
            | pkcs8

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
