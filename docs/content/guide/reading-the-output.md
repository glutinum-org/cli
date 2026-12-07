---
title: Reading the output
---

A generated file is a `module rec` holding one type per TypeScript declaration. This page shows the shapes you will meet. The [mapping reference](mapping.md) lists every construct.

## Functions and constructors

The values a package exports are static members of its `Exports` type. A function is imported by name, a class gets a constructor member marked `EmitConstructor`.

```fsharp
[<AbstractClass>]
[<Erase>]
type Exports =
    [<Import("format", "date-fns")>]
    static member format (date: Date, formatStr: string) : string = nativeOnly

    [<Import("Map", "leaflet"); EmitConstructor>]
    static member Map (element: string, ?options: MapOptions) : Map = nativeOnly
```

A `const` whose type is a function type or `typeof` a function is a method, the same as a function declaration. A `const` whose type is a named alias or an object type is a property.

A function, a variable or a class exported under another name, such as `export { expect as check }`, is generated under that name. A class also gets a type abbreviation under its declared name. An interface, a type alias or an enum keeps its declared name and gets a type abbreviation under the exported name.

Open the type to call them without the prefix:

```fsharp
open type Glutinum.DateFns.Exports

format (today, "yyyy-MM-dd")
```

Alias the type to call them under a name of your choice:

```fsharp
type DateFns = Glutinum.DateFns.Exports

DateFns.format (today, "yyyy-MM-dd")
```

## Overloads that differ by their result

Overloads that take the same F# arguments and return different types are kept, marked `AllowOverloadOnReturnType`. A conditional return type that no argument decides gives one such overload per branch without `infer`.

```fsharp
[<Import("resolve", "node:dns/promises"); AllowOverloadOnReturnType>]
static member resolve (hostname: string, rrtype: string) : JS.Promise<ResizeArray<AnyRecord>> = nativeOnly

[<Import("resolve", "node:dns/promises"); AllowOverloadOnReturnType>]
static member resolve<'Overload> (hostname: string, rrtype: string) : JS.Promise<SoaRecord> = nativeOnly
```

The overload without `'Overload` is the default. A call resolves to it when no type is expected.

Give the expected type to call another overload:

```fsharp
let soa: JS.Promise<SoaRecord> = resolve ("example.com", "SOA")
```

A type annotation in a pattern, `let! (soa: SoaRecord) = ...`, does not select an overload. Annotate the call instead.

These overloads need Fable 6 and FSharp.Core 11.

## Overloads per argument type

A generic function whose return type is a conditional type on the type of a parameter gets one overload per type the conditional tests, and a generic overload for the other types.

```ts
type Matchers<T> = T extends Page ? PageAssertions : T extends Locator ? LocatorAssertions : GenericAssertions;

declare function expect<T>(actual: T): Matchers<T>;
```

```fsharp
static member expect (actual: Page) : PageAssertions = nativeOnly
static member expect (actual: Locator) : LocatorAssertions = nativeOnly
static member expect<'T> (actual: 'T) : GenericAssertions = nativeOnly
```

F# calls the overload of the argument type. Other arguments call the generic overload.

A type tested in the false branch of a conditional on one of its base types is never matched, and it gets no overload.

When the result is not a single interface, it is a type in a module named after the type alias of the return type. The type is named after the type arguments of the alias, such as `MakeMatchers.OfLocator`. `void` and `{}` arguments are left out of the name. The generic overload returns the type of the constraint, `MakeMatchers.OfUnknown` without one. Signatures that return the same type arguments share the type. A member of the result that is the same type alias, such as `not`, refers back to that type:

```fsharp
expect.Invoke(locator).not.toBeVisible ()
expect.Invoke(promise).resolves.not.toBe 0
```

The parameter must be required and must not be a rest parameter.

A member whose type arguments nest deeper than one level, such as `resolves.resolves` with `Promise<Promise<void>>`, keeps the type alias.

A member copied by `Pick`, `Omit`, an intersection or a re-export has the same overloads.

An exported variable typed as such a function gets the same overloads. The type of the variable is a function type, or `typeof` such a function.

```ts
declare const check: <T>(actual: T) => Matchers<T>;

declare const again: typeof expect;
```

```fsharp
static member check (actual: Page) : PageAssertions = nativeOnly
static member check (actual: Locator) : LocatorAssertions = nativeOnly
static member check<'T> (actual: 'T) : GenericAssertions = nativeOnly
```

A variable typed by a type alias of a function type keeps the type alias.

A function exported under another name, such as `export { expect as check }`, has the same overloads under that name.

A property typed as a function does not get these overloads. It keeps its function type.

A part of the result that is an instantiation of another generic type alias is a type of its own. The results that contain it inherit it. It is named like the result, such as `Common.OfVoid`.

A part that is a type alias of an object type without type parameters is inherited from the interface of the alias, such as `FunctionAssertions`. The alias must be declared in the generated files.

A part made by a utility type such as `Pick` is in a module named after its first type argument that is an interface, a class or a type alias. It is named after the utility type and the type arguments of that argument, such as `GenericAssertions.Pick` for `Pick<GenericAssertions<void>, 'toBe'>` and `GenericAssertions.PickOfPromise` for `Pick<GenericAssertions<Promise<void>>, 'toBe'>`. The other type arguments are added to the name. Type arguments that are string or number literals are left out of the name. A part made by a utility type without such an argument is copied into the result.

A result that is itself made by a utility type is named the same way, such as `PageAssertions.Partial`. Without such an argument, it is a type named after the utility type and the argument type in the module of the function, such as `Exports.ExpectLists.RecordOfPage`.

A part that has a member with the same name as a member of another part is copied into the result. A type alias part with a call signature or an index signature is copied into the result.

## Interfaces and classes

Both become an F# interface with abstract members. A property is `with get, set`, a method is a member with named parameters.

```fsharp
[<AllowNullLiteral>]
[<Interface>]
type Map =
    abstract member setView: center: LatLng * zoom: float -> Map
    abstract member zoom: float with get, set
```

The static members of a class are `static member inline` on the interface, emitted as JavaScript. A static member with the same name as an instance member gets the suffix `_`, such as `Pair.id_`.

A value of type `typeof SomeClass` is the class itself. Its type is the interface `SomeClass.Constructor`, with a `Create` member for each constructor and the static members of the class:

```fsharp
let error = axios.AxiosError.Create("Request failed")
axios.AxiosError.ERR_NETWORK
```

## Optional members and parameters

An optional property is an `option`. An optional parameter takes `?`:

```fsharp
abstract member timeout: float option with get, set
abstract member connect: host: string * ?port: float -> unit
```

An optional method is a property of an optional function. This applies to an interface, a class, and the methods of `Partial<T>`:

```fsharp
abstract member close: (unit -> unit) option with get, set
```

An optional method with overloads, or with type parameters of its own, is a property of an optional callable interface. The interface has one `Invoke` per overload:

```ts
interface Emitter {
    on?(event: "close", listener: () => void): void;
    on?(event: "data", listener: (chunk: string) => void): void;
    get?<T>(key: string): T;
}
```

```fsharp
type Emitter =
    abstract member on: Emitter.On option with get, set
    abstract member get: Emitter.Get option with get, set

module Emitter =

    type On =
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string * listener: (unit -> unit) -> unit
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: string * listener: (string -> unit) -> unit

    type Get =
        [<Emit("$0($1...)")>]
        abstract member Invoke<'T>: key: string -> 'T
```

You call it with `emitter.on.Value.Invoke("close", fun () -> ())`.

## Unions

A union of string literals is a string enum you match on:

```fsharp
[<RequireQualifiedAccess>]
[<StringEnum(CaseRules.None)>]
type Position =
    | top
    | bottom
```

Other unions are `U2`, `U3` and so on, from `Fable.Core`. Pass a value with `U2.Case1`, read one with a match:

```fsharp
element.doc <- Some(U2.Case1 "text")

match request.params.["id"] with
| U2.Case1 single -> single
| U2.Case2 several -> String.concat "," several
```

A match works when the cases have distinct runtime types, a string and an array here. A case that is an interface cannot be tested: Fable warns and the branch is never taken.

A union in parameter position is generated as one overload per case, so `setView (paris, 13)` and `setView ((48.85, 2.35), 13)` both compile. There is no overload taking the union itself. Past `--max-overloads` combinations the parameter keeps its union type, and Fable.Core 5.4.0 converts a value of a case to it.

A named union, `type PathLike = string | Buffer | URL`, is an erased union of its own with a case per type, `PathLike.String`, `PathLike.Buffer`, `PathLike.URL`, an implicit conversion from each case, and an unchecked accessor per case, `path.AsString`. A case is named `Case1` when its type is anonymous or when two cases would share a name. A union written inline stays `U2`..`U9`, with the accessors `AsCase1`..`AsCase9` from `Glutinum.Types`.

## Objects you construct

An interface that describes a plain object gets a static `Create` member. Each property is a named argument. An optional property is an optional argument.

A property with a union type gives one `Create` overload per case. An interface with N properties gets at most `--max-overloads` multiplied by 16, divided by N, overloads. When the cases need more overloads than that, there is one `Create` that keeps the union types.

```fsharp
Leaflet.CircleMarkerOptions.Create(radius = 12.0)
```

A method of the interface is a function argument of `Create`:

```fsharp
Tooltip.Create(pos = 0.0, create = fun view -> createView view)
```

An interface with methods gets no `Create` when:

- A class or a global value has the same name, such as `Event`.
- It has a read-only property.
- Another type inherits it.
- A method is overloaded, is generic or returns `this`.

An object with only a string indexer, `{ [key: string]: string }`, gets a `Create` that takes its entries:

```fsharp
LineDecorationSpec.attributes.Create [ "class", "error"; "title", "Syntax error" ]
```

Use `jsOptions` to build an interface that has no `Create`:

```fsharp
jsOptions<MapOptions> (fun options -> options.zoom <- Some 13.0)
```

## Callbacks

A function type with one parameter is an F# lambda. With several it is a delegate, and F# converts a lambda to it at the call site. A named function type, `type Handler = (event: Event) => void`, follows the same rule:

```fsharp
app.get ("/users", RequestHandler(fun request response -> response.json users))
```

A lambda converts to a delegate only at a method argument. To set a property or to annotate a lambda, use the delegate type:

```fsharp
handlers.mousedown <- Some(DOMEventHandlers.mousedown (fun event view -> U2.Case1 false))
```

A callback that returns `any` or `unknown` returns `unit`.

## Arrays and tuples

An array is a `ResizeArray`. A `readonly` array in a return type is `ReadonlyArray` from `Glutinum.Types`, and a `ResizeArray` when it is a parameter, a case of a union with other cases, or the return type of a callback. A tuple is an F# tuple.

To give a `ReadonlyArray`, convert the value with `ReadonlyArray.ofArray`, `ofList`, `ofSeq` or `ofResizeArray`:

```fsharp
open Glutinum.Types

let names: ReadonlyArray<string> = ReadonlyArray.ofList [ "a"; "b" ]
```

A `number` is a `float`, also for a position or an index.

## Nested types

A type declared inside another, such as the type of an option or an event map, lives in a module named after the parent, `Map.Options`, `Editor.On`.

A type written inline in a signature is named after its member or parameter, in PascalCase. The `options` parameter of `hoverTooltip` is `Exports.HoverTooltip.Options`. The `button` option of `Locator.click` is `Locator.Click.Options.Button`:

```fsharp
Locator.Click.Options.Create(button = Locator.Click.Options.Button.right)
```

The module of a static member whose name starts with a capital letter has the suffix `__`.

A function type in a named type lives in a module named after that type, `DOMEventHandlers.Mousedown`.

## Intersections

An intersection of interfaces, `A & B`, is an interface that inherits `A` and `B`. When no side is an interface, such as a union alias, the intersection is its first type.

## Methods that return `this`

A method that returns `this` returns the declaring type. Each subclass gets its own copy of a method that returns a type of `this`, such as `Range<this>`. On `Decoration`, `range` returns `Range<Decoration>`.

## Event maps

An event name is a key of the event map. The key gives the type of the event to the listener:

```fsharp
window.addEventListener (Web.WindowEventMap.Keys.keydown, fun event -> console.log event.key)
```

## Namespaces

A namespace is a module. Its functions are on the `Exports` type of the module, its types beside it.

```fsharp
Node.fs.Exports.readFileSync ("file.txt", "utf8")
```

## Enums

A numeric enum is an F# enum. A string enum is a string enum. An enum mixing both is an erased union, its members are constants:

```fsharp
[<RequireQualifiedAccess>]
[<Erase>]
type Level =
    | String of string
    | Number of float
    static member inline Verbose: Level = Level.String "verbose"
    static member inline Error: Level = Level.Number 2.0
```
