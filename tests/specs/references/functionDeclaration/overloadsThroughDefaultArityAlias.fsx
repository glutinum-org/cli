module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("verify", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member verify<'P> (jwt: string, getKey: GetKey<U2<CryptoKey, JS.Uint8Array>>) : JS.Promise<Exports.verify__<'P, U2<CryptoKey, JS.Uint8Array>>> = nativeOnly
    [<Import("verify", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member verify (jwt: string, getKey: GetKey<U2<CryptoKey, JS.Uint8Array>>) : JS.Promise<Exports.verify___1> = nativeOnly
    [<Import("verify", "REPLACE_ME_WITH_MODULE_NAME")>]
    static member verify<'P> (jwt: string, key: JS.Uint8Array) : JS.Promise<Exports.verify___2<'P>> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Header =
    abstract member alg: string with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (alg: string) : Header = nativeOnly

type GetKey<'KeyType> =
    Header -> JS.Promise<'KeyType>

[<AllowNullLiteral>]
[<Interface>]
type Result<'P> =
    abstract member payload: 'P with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (payload: 'P) : Result<'P> = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
type Resolved<'K> =
    abstract member key: 'K with get, set
    [<ParamObject; Emit("$0")>]
    static member Create (key: 'K) : Resolved<'K> = nativeOnly

type GetKey =
    GetKey<U2<CryptoKey, JS.Uint8Array>>

module Exports =

    [<AllowNullLiteral>]
    [<Interface>]
    type verify__<'P, 'KeyType> =
        abstract member payload: 'P with get, set
        abstract member key: 'KeyType with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (payload: 'P, key: 'KeyType) : verify__<'P, 'KeyType> = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type verify___1 =
        abstract member payload: string with get, set
        abstract member key: U2<CryptoKey, JS.Uint8Array> with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (payload: string, key: CryptoKey) : verify___1 = nativeOnly
        [<ParamObject; Emit("$0")>]
        static member Create (payload: string, key: JS.Uint8Array) : verify___1 = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type verify___2<'P> =
        abstract member payload: 'P with get, set
        abstract member key: JS.Uint8Array option with get, set
        [<ParamObject; Emit("$0")>]
        static member Create (payload: 'P, ?key: JS.Uint8Array) : verify___2<'P> = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
