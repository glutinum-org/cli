module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AllowNullLiteral>]
[<Interface>]
type Locale =
    abstract member hello: config: Locale.Hello.Config -> string

module Locale =

    module Hello =

        [<AllowNullLiteral>]
        [<Interface>]
        type Config =
            abstract member verbose: bool with get, set
            [<ParamObject; Emit("$0")>]
            static member Create (verbose: bool) : Config = nativeOnly

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
