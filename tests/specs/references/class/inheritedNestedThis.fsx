module rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("Range", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Range<'T> () : Range<'T> = nativeOnly
    [<Import("RangeValue", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member RangeValue () : RangeValue = nativeOnly
    [<Import("Decoration", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member Decoration () : Decoration = nativeOnly
    [<Import("WidgetDecoration", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
    static member WidgetDecoration () : WidgetDecoration = nativeOnly

[<AllowNullLiteral>]
[<Interface>]
[<Import("Range", "REPLACE_ME_WITH_MODULE_NAME")>]
type Range<'T> =
    abstract member from: float with get, set
    abstract member value: 'T with get, set

[<AllowNullLiteral>]
[<Interface>]
[<Import("RangeValue", "REPLACE_ME_WITH_MODULE_NAME")>]
type RangeValue =
    abstract member eq: other: RangeValue -> bool
    abstract member range: from: float * ?``to``: float -> Range<RangeValue>
    abstract member copy: unit -> RangeValue

[<AllowNullLiteral>]
[<Interface>]
[<Import("Decoration", "REPLACE_ME_WITH_MODULE_NAME")>]
type Decoration =
    inherit RangeValue
    abstract member spec: obj with get, set
    abstract member range: from: float * ?``to``: float -> Range<Decoration>

[<AllowNullLiteral>]
[<Interface>]
[<Import("WidgetDecoration", "REPLACE_ME_WITH_MODULE_NAME")>]
type WidgetDecoration =
    inherit Decoration
    abstract member widget: string with get, set
    abstract member range: from: float * ?``to``: float -> Range<WidgetDecoration>

(***)
#r "nuget: Fable.Core"
#r "nuget: Glutinum.Types"
(***)
