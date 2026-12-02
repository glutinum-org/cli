module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

type Fn =
    delegate of x: Fn -> Fn

type Thunk =
    delegate of unit -> Thunk

type Reducer =
    delegate of state: float * next: Reducer -> Reducer

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
