---
last_commit_released: 84e625c1ef0f6eff8435c9fee4124ef1a1d4c7a5
name: Glutinum.Converter.CLI
exclude:
  - src/Glutinum.Types/
  - bindings/
updaters:
  - package.json:
      file: package.json
  - regex:
      file: src/Glutinum.Converter/Prelude.fs
      pattern: (?<=let VERSION = ").*(?=")
---

# Changelog

All notable changes to this project will be documented in this file.

This project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 1.0.0-beta.19 - 2026-12-07

### 🚀 Features

* Generate an overload per type a conditional return type tests ([54ecddc](https://github.com/glutinum-org/cli/commit/54ecddcf3508c4b7c31051c945fa66b2007f672c))
* Specialize copied members and re-exported functions ([402f0d4](https://github.com/glutinum-org/cli/commit/402f0d489357fff0843899967459d254e561a8e4))
* Share the types of an alias instantiation under the alias module ([28e25ba](https://github.com/glutinum-org/cli/commit/28e25baa016e86e01643e26c35df75689aba16cc))
* Share the generic alias parts of an alias instantiation ([677c48f](https://github.com/glutinum-org/cli/commit/677c48f39ed1b5e197021deb33c46e4c79d70969))
* Expose the Error constructor in Glutinum.Types ([9e46229](https://github.com/glutinum-org/cli/commit/9e462292bb8ff280284061b3b46881be76e96efa))
* Inherit declared alias parts and name utility parts by their type ([c702be0](https://github.com/glutinum-org/cli/commit/c702be02f69b7d84d28b384996829cc775c68470))
* Specialize function-typed variables and namespace exports ([e119c7f](https://github.com/glutinum-org/cli/commit/e119c7f300b4c99a78784165330981b1faba4fc8))
* Keep the overloads and type parameters of an optional method ([84e625c](https://github.com/glutinum-org/cli/commit/84e625c1ef0f6eff8435c9fee4124ef1a1d4c7a5))

### 🐞 Bug Fixes

* Name, type parameters and identity of specialized types ([f8c8d67](https://github.com/glutinum-org/cli/commit/f8c8d67d75cf8047259854147c0a663d48fc1c3d))
* Inherit Fable.Core interfaces and test DOM types in overloads ([39222fa](https://github.com/glutinum-org/cli/commit/39222fa5147ac78437e8c7230efcad60c07b2cfc))
* Keep independent tested types and external interface bases ([aeec978](https://github.com/glutinum-org/cli/commit/aeec9786d0b28e134da856d79bb79399add53679))
* Mapped type modifiers, imported interfaces and renamed exports ([0c3b98a](https://github.com/glutinum-org/cli/commit/0c3b98aa47cd284f6d51fec7a50721130836e7ed))
* Read a Readonly union of tuples as the union ([95b45aa](https://github.com/glutinum-org/cli/commit/95b45aa1bca71fc7da960b76c92a69e94925008a))
* Make the methods of Partial and optional class methods optional ([396c8cb](https://github.com/glutinum-org/cli/commit/396c8cb07c5a9e27fa987d0fcee92498e4ebd7a3))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/da1032000dabd907a1e9c97e7fdd5fa822d18f4a..84e625c1ef0f6eff8435c9fee4124ef1a1d4c7a5)</small></strong>

## 1.0.0-beta.18 - 2026-12-07

### 🐞 Bug Fixes

* Rename only the union cases that shadow an enum ([da10320](https://github.com/glutinum-org/cli/commit/da1032000dabd907a1e9c97e7fdd5fa822d18f4a))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/695e2062b08988a7ae43013aea3e34fb863dd56f..da1032000dabd907a1e9c97e7fdd5fa822d18f4a)</small></strong>

## 1.0.0-beta.17 - 2026-12-04

### 🚀 Features

* Overloads that differ by their return type ([0af4fa7](https://github.com/glutinum-org/cli/commit/0af4fa7a421b6fc48495d3d9da368655efaad7a0))
* Name the types of a member or parameter in PascalCase ([8eeed4c](https://github.com/glutinum-org/cli/commit/8eeed4c6dc5fa3abae02945f6d7aa50e13d1f390))

### 🐞 Bug Fixes

* Read radix and separated numeric literals without TryParse ([ac7483f](https://github.com/glutinum-org/cli/commit/ac7483f53ac0817e4aee73a976352598926b8c62))
* Generate a string enum alias as a static member ([c638c0e](https://github.com/glutinum-org/cli/commit/c638c0e912c8ae4289f87355a93e8af850f784ab))
* Show the AutoOpen and CompiledValue attributes in the AST viewer ([4ab7767](https://github.com/glutinum-org/cli/commit/4ab776764e02471cf149c6baf65b0644f13be67a))
* Keep the type arguments and namespaces of a union alias reference ([7ca949b](https://github.com/glutinum-org/cli/commit/7ca949ba3172ab2ded1551e58cd39a1967f80dc7))
* Read NonNullable as its argument without null ([47e43ac](https://github.com/glutinum-org/cli/commit/47e43acf3ebe1158197675ff92fdacc097a4f184))
* Merge the members of one enum in a union ([8af1f35](https://github.com/glutinum-org/cli/commit/8af1f355834dc0bb4a3a56630fcbd33bcbdf6e68))
* Rename erased union cases that shadow an enum ([abcf8af](https://github.com/glutinum-org/cli/commit/abcf8af56036a2e8278c943898a64ddb2d3ba8f1))
* Import the values of a types-only subpath from its runtime entry ([48bb27e](https://github.com/glutinum-org/cli/commit/48bb27ef0ac21fa38d48936569dd97991ba3d959))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/0105c32ffacd385ec60ab750e6eab562ca85912a..695e2062b08988a7ae43013aea3e34fb863dd56f)</small></strong>

## 1.0.0-beta.16 - 2026-12-03

### 🐞 Bug Fixes

* No warning for the keys of the lib Omit ([d9fa47c](https://github.com/glutinum-org/cli/commit/d9fa47cb34493f378701ccba50b5e729686d308b))
* Read InstanceType of a constrained type parameter ([e388477](https://github.com/glutinum-org/cli/commit/e388477a9418bd8ae676b49d9af5f03bce3979d4))
* Avoid inheriting an interface with two instantiations ([1d585b1](https://github.com/glutinum-org/cli/commit/1d585b168c31f86a3d141090c135974200e4e1ae))
* Put the static suffix inside escaped names ([7d0a849](https://github.com/glutinum-org/cli/commit/7d0a849ed178fe87c9aea03f0f60e863a445cba4))
* Type parameters of a global interface declared in several files ([2f7f45e](https://github.com/glutinum-org/cli/commit/2f7f45e88b91341cf1b3330aadd8268cabe58e52))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/559c3cbe98aa5fd79a154633a5f00ed415cc2fc4..0105c32ffacd385ec60ab750e6eab562ca85912a)</small></strong>

## 1.0.0-beta.15 - 2026-12-03

### 🚀 Features

* A `const` of function type is a method like a function declaration ([1dd706b](https://github.com/glutinum-org/cli/commit/1dd706b3f1392a1f8ec2ffe9fbb2304026e4601b))
* `typeof SomeClass` is a `Constructor` interface of the class ([da70b4c](https://github.com/glutinum-org/cli/commit/da70b4cc4e3ec16cc4da88c4cea21da280b39e22))

### 🐞 Bug Fixes

* A function alias returning its own type parameter is obj ([95ed255](https://github.com/glutinum-org/cli/commit/95ed255783c1f461e43f7f958c74727b4962cb76))
* Unexported declarations of a package get no import ([63e765c](https://github.com/glutinum-org/cli/commit/63e765c5603d04ef78b628df69922cf5f648e051))
* Recursive function and array aliases keep their type ([15a8432](https://github.com/glutinum-org/cli/commit/15a8432519e509e3cb37f5b5b5c6f6f82962bea7))
* A union of tagged interfaces is a tagged union ([7e38974](https://github.com/glutinum-org/cli/commit/7e3897486bb54bef5cc9c862f546cd593bca46d2))
* Crashes and compile errors found converting new libraries ([f3f106d](https://github.com/glutinum-org/cli/commit/f3f106d57a84dde2f2af9333f38ae00244d75cbd))
* Constructs found by updating the Node and Web declarations ([9d62980](https://github.com/glutinum-org/cli/commit/9d6298077a3d4cf7bea8d7f45bc86e23378a610c))
* Create for methods and dictionaries, this in inherited methods ([183e5e4](https://github.com/glutinum-org/cli/commit/183e5e435266d09be64f90b68fb63e81fe5f8eda))
* The `Emit` of a static member is on one line ([cd46fe1](https://github.com/glutinum-org/cli/commit/cd46fe1e9d325f4242dafca16c936241b79b3694))
* A static member named like an instance member gets the suffix `_` ([9fcada2](https://github.com/glutinum-org/cli/commit/9fcada224dfd9c43447a386957e8ac7bd7f82137))
* Default re-exports, `Error` subclasses and lib types in packages ([e077845](https://github.com/glutinum-org/cli/commit/e07784580e8612c610009ac30809e2a6dfa9c1de))
* Union cases that alias the same primitive are one case ([6b2892b](https://github.com/glutinum-org/cli/commit/6b2892b8a59c4d6c98e4293f12d33c160839b88e))
* A generic call signature is a generic `Invoke` ([7313089](https://github.com/glutinum-org/cli/commit/731308929a2a3717b874a848ba5329c9505c8e01))
* An indexed access over all keys is a named union ([9ceafa1](https://github.com/glutinum-org/cli/commit/9ceafa1f0259da9da7fd240ef29776a5406d7e4d))
* A computed member name is the value of its constant ([aadcdd9](https://github.com/glutinum-org/cli/commit/aadcdd90790d53de6665891ff6edba4544d587c2))
* A class property without a type is typed by its initializer ([ebd8d4b](https://github.com/glutinum-org/cli/commit/ebd8d4b8e46201353ef380217f5ef72fcbe4dced))
* `T extends object` keeps `T`, an uninferable type parameter its default ([630ee79](https://github.com/glutinum-org/cli/commit/630ee7944c5f7d2e82ea5158ba38415e37559766))
* A literal type argument is read as its named constraint ([36a3a5b](https://github.com/glutinum-org/cli/commit/36a3a5b606665c9816d15a7716511c84d5604a22))
* `Awaited` unwraps the promise ([8ad6106](https://github.com/glutinum-org/cli/commit/8ad6106efd5f65da7bef58d176d99df677c7caf4))
* A rest parameter of tuple type takes `obj []` ([09c1b9d](https://github.com/glutinum-org/cli/commit/09c1b9d240894b5dabad4b3bd6eb5c31ea4741d1))
* Read checker types that were unsupported node kinds ([c6d3ea9](https://github.com/glutinum-org/cli/commit/c6d3ea991e612c737652cfcae4b0c627701c4b4a))
* Re-export a type whose type parameters have constraints ([7828607](https://github.com/glutinum-org/cli/commit/7828607763c62290a7195fb08c5fee91f0cbcce6))
* The doc of an alias that becomes an interface is kept ([3b5bb6e](https://github.com/glutinum-org/cli/commit/3b5bb6ee73d89c3cf4ef34ca27d3464e6c830c77))
* A bundler suffix `$1` is `_1` ([77d8925](https://github.com/glutinum-org/cli/commit/77d8925ab57bc84321d8c64a0ac5424b298a913d))
* Cap the `Create` overloads of an interface with many properties ([4d5282e](https://github.com/glutinum-org/cli/commit/4d5282e408b5a26243bdff73c1432d02ea29b0b7))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/83e5c35dd47aae5100e668824a58a7af9e1de1b0..559c3cbe98aa5fd79a154633a5f00ed415cc2fc4)</small></strong>

## 1.0.0-beta.14 - 2026-10-13

### 🐞 Bug Fixes

* Readonly of a lib type, heritage across packages ([83e5c35](https://github.com/glutinum-org/cli/commit/83e5c35dd47aae5100e668824a58a7af9e1de1b0))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/0f21d0b4daca1c9107867731700c8f50a02a1592..83e5c35dd47aae5100e668824a58a7af9e1de1b0)</small></strong>

## 1.0.0-beta.13 - 2026-10-13

### 🐞 Bug Fixes

* One op_Implicit per type on a union ([0f21d0b](https://github.com/glutinum-org/cli/commit/0f21d0b4daca1c9107867731700c8f50a02a1592))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/ffb5dd3ac2179fc89380b0be9b3795ce3f122ea4..0f21d0b4daca1c9107867731700c8f50a02a1592)</small></strong>

## 1.0.0-beta.12 - 2026-10-13

### 🚀 Features

* A named union is an erased union with accessors ([ffb5dd3](https://github.com/glutinum-org/cli/commit/ffb5dd3ac2179fc89380b0be9b3795ce3f122ea4))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/b95d8d46d4857a31bdb593ea54511393697784b8..ffb5dd3ac2179fc89380b0be9b3795ce3f122ea4)</small></strong>

## 1.0.0-beta.11 - 2026-10-13

### 🐞 Bug Fixes

* No overload takes the union beside its cases ([116b1f7](https://github.com/glutinum-org/cli/commit/116b1f712d8062c92f20b7fb5a2619fc4ca5bc3c))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/42b6e92c8dfd64043e8db65908bb4c85d97ee516..b95d8d46d4857a31bdb593ea54511393697784b8)</small></strong>

## 1.0.0-beta.10 - 2026-10-13

### 🐞 Bug Fixes

* A re-exported function alias keeps its arity ([3baed08](https://github.com/glutinum-org/cli/commit/3baed08eb8d90243c6027c41d38847cff7895f0e))
* Readonly array properties are ResizeArray in Create ([42b6e92](https://github.com/glutinum-org/cli/commit/42b6e92c8dfd64043e8db65908bb4c85d97ee516))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/44ca64c78db5d575f404fd639ead10a50eaa7e2d..42b6e92c8dfd64043e8db65908bb4c85d97ee516)</small></strong>

## 1.0.0-beta.9 - 2026-10-12

### 🐞 Bug Fixes

* A generic alias of an object literal stays a reference ([6ab8be3](https://github.com/glutinum-org/cli/commit/6ab8be357125f35278513ebb2ea6875adb42b93c))
* Readonly arrays in unions are ResizeArray ([6c5a28f](https://github.com/glutinum-org/cli/commit/6c5a28fb1817d63c32037d6ebfa517899be9f795))
* A self-referencing union alias is an erased union ([b86d9e2](https://github.com/glutinum-org/cli/commit/b86d9e24c7cae5b92af5c719f32842bd083c5350))
* Create expands a union alias property ([44ca64c](https://github.com/glutinum-org/cli/commit/44ca64c78db5d575f404fd639ead10a50eaa7e2d))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/3163b97e9972619bffb301e99678973ed3857472..44ca64c78db5d575f404fd639ead10a50eaa7e2d)</small></strong>

## 1.0.0-beta.8 - 2026-10-12

### 🚀 Features

* ReadonlyArray helpers in Glutinum.Types ([3163b97](https://github.com/glutinum-org/cli/commit/3163b97e9972619bffb301e99678973ed3857472))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/e1058ae6bee597cc187ed10925d0cf9529f279bb..3163b97e9972619bffb301e99678973ed3857472)</small></strong>

## 1.0.0-beta.7 - 2026-10-09

### 🐞 Bug Fixes

* Constructs found by compiling 21 candidate packages ([e1058ae](https://github.com/glutinum-org/cli/commit/e1058ae6bee597cc187ed10925d0cf9529f279bb))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/ef5678e05c1cc95590a4afe7d63c3133d9a70d3f..e1058ae6bee597cc187ed10925d0cf9529f279bb)</small></strong>

## 1.0.0-beta.6 - 2026-10-09

### 🚀 Features

* A named function type with one parameter is an F# lambda, not a delegate ([ef5678e](https://github.com/glutinum-org/cli/commit/ef5678e05c1cc95590a4afe7d63c3133d9a70d3f))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/9612425df7d3dc823d984920fb0505f00e954a2b..ef5678e05c1cc95590a4afe7d63c3133d9a70d3f)</small></strong>

## 1.0.0-beta.5 - 2026-10-09

### 🐞 Bug Fixes

* Copy and report the code shown in package mode of the web app ([2d49047](https://github.com/glutinum-org/cli/commit/2d4904704474cefbe67298a16ece11d01dd6b18b))
* Import or global attribute on the class types, a type test needs the class ([9612425](https://github.com/glutinum-org/cli/commit/9612425df7d3dc823d984920fb0505f00e954a2b))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/25e4e950d6172c66305950971f9e7b1340592cc5..9612425df7d3dc823d984920fb0505f00e954a2b)</small></strong>

## 1.0.0-beta.4 - 2026-10-07

### 🚀 Features

* Generate an erased union for a union above nine cases ([c0d3387](https://github.com/glutinum-org/cli/commit/c0d3387458b6ae1245f6d2e413955151e0337331))
* Generate Create for every interface made of properties ([d458929](https://github.com/glutinum-org/cli/commit/d45892922c5e3554fce201c7b8d4d2e65ffc73bd))

### 🐞 Bug Fixes

* Give the checker no enclosing declaration without a source file ([db92a4e](https://github.com/glutinum-org/cli/commit/db92a4efcc5c2d9b75073bbe86d9a818c1dfc048))
* Unwrap the option of an optional parameter sealed to a nullable constraint ([d6d2f1f](https://github.com/glutinum-org/cli/commit/d6d2f1f3cf17dff4227c163b86ff050c36d9cc4d))
* Print one erased cast for the typed array names Fable.Core shares ([25e4e95](https://github.com/glutinum-org/cli/commit/25e4e950d6172c66305950971f9e7b1340592cc5))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/f7edba103bf435df7b4f7be955725218d61f7e5a..25e4e950d6172c66305950971f9e7b1340592cc5)</small></strong>

## 1.0.0-beta.3 - 2026-10-02

### 🚀 Features

* Create a param object for an object literal type alias ([89ca42b](https://github.com/glutinum-org/cli/commit/89ca42be6ca5a724dabd3f6c3b3fabf920959e95))
* Name the values of a boolean in a literal union ([410e23a](https://github.com/glutinum-org/cli/commit/410e23ad7f696c07083dc9f7f2e407af28703b97))
* Create a param object for a base interface ([08037e0](https://github.com/glutinum-org/cli/commit/08037e0e66b48a107b90f85e5646fd7b2428b813))
* Create a param object for a nested or generic interface ([5d4f7ef](https://github.com/glutinum-org/cli/commit/5d4f7ef256bb99fd4d034d33141fabb632392198))
* Create a param object for every interface used as an argument ([b49f371](https://github.com/glutinum-org/cli/commit/b49f371cd21d278adce456ff54c903d5d107f00f))
* Resolve Omit and Pick with the TypeScript checker ([c4e7939](https://github.com/glutinum-org/cli/commit/c4e7939eea34dac6dca7c941c58825176bcbc4d0))
* Name a module after the subpath exporting its declarations ([ccdfba7](https://github.com/glutinum-org/cli/commit/ccdfba77319b564bc26daa1be5f72f7aa6375264))
* Nest the module of an unpublished file after its directories ([c9bbfee](https://github.com/glutinum-org/cli/commit/c9bbfeea84763c50fa9a22a6a76174d13624907f))
* Spell a subpath module as the exports map does ([1091945](https://github.com/glutinum-org/cli/commit/109194540e560e1c337fd7fa31d26d8bd618e2d5))
* Hoist the declarations of an unpublished file to the package module ([7933519](https://github.com/glutinum-org/cli/commit/7933519ede82c26ce4485e3b4a193acf371ef278))
* Name a default exported variable as the package publishes it ([22b9ac5](https://github.com/glutinum-org/cli/commit/22b9ac5e5ceff599e5fd846854a08d192f8904bb))
* Import a Node built-in through its node: alias ([f07b5de](https://github.com/glutinum-org/cli/commit/f07b5de65cf1c77215b1fb4204b155247815589d))
* Nest an ambient module of a script after its specifier ([7ba3ef7](https://github.com/glutinum-org/cli/commit/7ba3ef747e426d45700f97c4be771f7b855f814e))
* Resolve conditional types with the type checker ([dc4fa6f](https://github.com/glutinum-org/cli/commit/dc4fa6fa2a488490e37c9bb9381191bf47744de0))
* Give the Omit and Pick of a generic base a Create factory ([0e98a45](https://github.com/glutinum-org/cli/commit/0e98a45de96476e7e2e6c19f8dd57dacef7b52c9))
* Read an intersection with an empty type literal as its other member ([e8e88ad](https://github.com/glutinum-org/cli/commit/e8e88ad39f9946a65dbb97dadd204703b99ea54e))
* Load @types/node as a global type package when it is installed ([33d7b3e](https://github.com/glutinum-org/cli/commit/33d7b3e560a0b81c3a46dd14e0c42a051d4bb935))
* Overload a method per branch of a conditional over its type parameter ([0383ce8](https://github.com/glutinum-org/cli/commit/0383ce8863871f79572d92e00c6cbb2cbd2db0ba))
* Generate the globals of a script with --global ([11dc6df](https://github.com/glutinum-org/cli/commit/11dc6df038be8e662917de2c132bf2aa3bd97710))
* Cap the overloads of a signature with --max-overloads ([4b2b5ef](https://github.com/glutinum-org/cli/commit/4b2b5ef6ea07b2b11480286aeaab0c9310e5891e))
* Overload a dictionary parameter with a type parameter ([5497f67](https://github.com/glutinum-org/cli/commit/5497f6703f380346d447d96396a794e8353d3730))
* Generate Create for an option bag with an index signature ([13b31fb](https://github.com/glutinum-org/cli/commit/13b31fbf0329b991766c8cc335e3d6db26173234))

### 🐞 Bug Fixes

* Drop a parameter that can only be undefined ([5fee048](https://github.com/glutinum-org/cli/commit/5fee0484fe34ed6acb3bd55bd79d95616e131b94))
* An optional method is an optional function member ([efba79c](https://github.com/glutinum-org/cli/commit/efba79cb45418c8920784afae710113cd33c9849))
* Flatten an intersection with a class into its members ([87df98b](https://github.com/glutinum-org/cli/commit/87df98b46d105e0b3e95bbe521290ece96ce62e0))
* Render the missing AST fields in the web viewers ([691435c](https://github.com/glutinum-org/cli/commit/691435c0e028cb9b5d3a7b7d472461f85c14a1aa))
* Inherit the class of an intersection instead of falling back to obj ([af3932d](https://github.com/glutinum-org/cli/commit/af3932d321f514f26cca270735b75c4faa6e81bc))
* Make overloads sharing their required parameters distinguishable ([4dda3b4](https://github.com/glutinum-org/cli/commit/4dda3b49d9323e6196e65234ffd078328cf5555c))
* Import a declaration from the public entry exporting it ([3970d67](https://github.com/glutinum-org/cli/commit/3970d6703ee8ae3e4480261cf0ad402509478574))
* Keep the union overload beside the expanded arms ([aeb7f13](https://github.com/glutinum-org/cli/commit/aeb7f1360356ec586bd3a3792cccc93f35f6a76f))
* Recover the declarations generated as empty types ([8ac0e98](https://github.com/glutinum-org/cli/commit/8ac0e98d2854b26b2c7d72676e718057fa7489cc))
* Name an anonymous array element type Item ([0310ab7](https://github.com/glutinum-org/cli/commit/0310ab700c56bd70fc0aa638b44ce3d7fbe5a0eb))
* Read a Pick of unbound keys as obj ([43cd73e](https://github.com/glutinum-org/cli/commit/43cd73edf328cadcf1fdb72e307912a81d996fe4))
* Resolve the entry of a package with an exports map from the map ([bcd9339](https://github.com/glutinum-org/cli/commit/bcd9339b99da2f9b1fb6fee451c7334adc38b929))
* Read the declared type of a default exported variable ([7413dfe](https://github.com/glutinum-org/cli/commit/7413dfe3a173215d1857d2c7bfb3ea58d50c2726))
* Number an anonymous type inside its module ([326837f](https://github.com/glutinum-org/cli/commit/326837fc97f3e1be8a131c6e5b9cd8900f20a4c7))
* Print a typed union case without a blank line after it ([f1b25b3](https://github.com/glutinum-org/cli/commit/f1b25b3622ceb385d1bbd8fc3d4d91a45f24ac3c))
* Keep a union alias a reference inside its own cases ([80d9665](https://github.com/glutinum-org/cli/commit/80d9665f0e9bd3b799d8d8a3095c3efd33a1f3f3))
* Read Omit and Pick of a self-referencing or global base ([5fbe693](https://github.com/glutinum-org/cli/commit/5fbe69360e5643a160ab7d8c1a7e0db5a0a4df27))
* Compile the msal-browser binding ([63b31fc](https://github.com/glutinum-org/cli/commit/63b31fcdbb2f2460f47e483752db3e4962051959))
* Compile the sortablejs and i18next bindings ([86f4d0c](https://github.com/glutinum-org/cli/commit/86f4d0c408075a3ef68eefa9c52185c33d991812))
* Import a default declared through the export list ([84b3381](https://github.com/glutinum-org/cli/commit/84b33812304c5c5db02b341733356dd8f9d7d6d1))
* Qualify a type reaching another namespace through a member, a delegate or an alias ([905efc1](https://github.com/glutinum-org/cli/commit/905efc1f4979505521c3eb6062607c69f3d1b127))
* Drop the heritage a redeclared method makes ambiguous ([31bcafa](https://github.com/glutinum-org/cli/commit/31bcafa2c3349947cafd082281ab18445e8c22e1))
* Store a declaration read several times once in the type memory ([4eec086](https://github.com/glutinum-org/cli/commit/4eec086ad00c53319085c9b521389e2084a9b1e5))
* Drop the protected members of a class ([22228fc](https://github.com/glutinum-org/cli/commit/22228fcf1772b4f73a7c03fbf2b6cd4f917fd474))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/bc253d603fb4d98975432ad990924d4c3ddd58c6..f7edba103bf435df7b4f7be955725218d61f7e5a)</small></strong>

## 1.0.0-beta.2 - 2026-09-28

### 🚀 Features

* Parse the CLI arguments with commander ([1ca4229](https://github.com/glutinum-org/cli/commit/1ca42290e05449b6df95fdac3f3f4b81a696b500))
* Create a param object for an intersection type ([8cf8ce7](https://github.com/glutinum-org/cli/commit/8cf8ce792abf38db53808f520d6932b9e3836fe8))
* Convert a value into an erased union implicitly ([92cf675](https://github.com/glutinum-org/cli/commit/92cf6755bb1db1a5a395f767b0518fe6ada61852))

### 🐞 Bug Fixes

* Type test a JavaScript error against its imported class ([086325d](https://github.com/glutinum-org/cli/commit/086325d075b62a90dc75194f4400412129d7683a))
* Type a method of a param object as a function ([214cf4a](https://github.com/glutinum-org/cli/commit/214cf4a8e7edb1486e14cf7d190d3acae5b5cec4))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/21b5bdf926daf6e2939b61a241861beb1a0623a6..bc253d603fb4d98975432ad990924d4c3ddd58c6)</small></strong>

## 1.0.0-beta.1 - 2026-09-27

### 🏗️ Breaking changes

* An object type is an interface with a `Create` static member ([7e36e60](https://github.com/glutinum-org/cli/commit/7e36e609984c8ff806a258bc94cb8fca3e6a39e3))

### 🚀 Features

* Warn when a single file re-exports from another file ([76d13e1](https://github.com/glutinum-org/cli/commit/76d13e15358cd4397b2a64c9733e0a506504a79d))
* A delegate typed property is callable as a method ([a3bced8](https://github.com/glutinum-org/cli/commit/a3bced8f8660de802f810203cf5c8caea3ddc509))
* Run on TypeScript 6 with a compiler binding generated by Glutinum ([6a10fac](https://github.com/glutinum-org/cli/commit/6a10fac67e6aa9231b5d2bd49f63f86331cdb600))
* Add a Glutinum-generated binding for @ts-morph/bootstrap ([c982940](https://github.com/glutinum-org/cli/commit/c982940fb8c22f621854d8673ccca051aba68651))
* Emit callable members as `Emit` attributes so bindings stay pure interop ([31df455](https://github.com/glutinum-org/cli/commit/31df455fd87195c4cdfdb358e6dc194b91e1a11d))

### 🐞 Bug Fixes

* A types-only package generates no import ([cb6356b](https://github.com/glutinum-org/cli/commit/cb6356bad5d9ef17e35a3e61b2ddc9ea679bf223))
* Only a subpath entry is named after its folder ([9c58b28](https://github.com/glutinum-org/cli/commit/9c58b28a896c574188e68ecd31d92cbed193fdf5))
* A type imported from a package that is not installed is obj ([eb18036](https://github.com/glutinum-org/cli/commit/eb180364cde4a9c54fc0b56008e4dd173684e5e5))
* `typeof` a namespace is the `Exports` of its module ([017cf78](https://github.com/glutinum-org/cli/commit/017cf786dbbde9356f581232b7a34e84e12ad50a))
* An anonymous type reached twice is one definition ([9310a98](https://github.com/glutinum-org/cli/commit/9310a98f75f1db9c870d71955859400ae9a238c5))
* An overload subsumed by a longer one is erased ([e9e348e](https://github.com/glutinum-org/cli/commit/e9e348e897ae0779fee2b27c2fd571bc1bd18554))
* A markdown fence in an Obsolete message is escaped ([ecefd60](https://github.com/glutinum-org/cli/commit/ecefd60588f95329426a6b64047796ad9226eff6))
* A Record alias keeps its constrained type parameter ([9ffc8c3](https://github.com/glutinum-org/cli/commit/9ffc8c3239222306136838a9825bdbe72b6dbb5b))
* A keyof map used by a call signature generates its Key type ([a88ae1a](https://github.com/glutinum-org/cli/commit/a88ae1a1a4c79ef2ddc3db7ab004ee4b2446ebf3))
* A type parameter default follows the chain to its constraint ([11b0aff](https://github.com/glutinum-org/cli/commit/11b0aff53f6bb63ae8fb52ecb7b209b769e5b973))
* A dropped type parameter constraint or default exposes no type ([2276503](https://github.com/glutinum-org/cli/commit/22765030704d8f68142daea55ace2ff528f19f56))
* An anonymous type declares the type parameters its members use ([eabdb5f](https://github.com/glutinum-org/cli/commit/eabdb5f2fe2620136e425518a8c0d0d043eddf5f))
* A `Create` member names each property once ([d717565](https://github.com/glutinum-org/cli/commit/d717565bf3aabe4f3f3e4aae6232823a6985d4dd))
* A conditional alias naming itself no longer crashes ([498c8fa](https://github.com/glutinum-org/cli/commit/498c8fa3f039c7c664aa28d36e2f714b13221730))
* A `Readonly` type declares the type parameters its members use ([dad5ae4](https://github.com/glutinum-org/cli/commit/dad5ae4811a17cc7a533df1b320d519ee9aae71f))
* An inherited signature declares its own type parameters ([e42b929](https://github.com/glutinum-org/cli/commit/e42b929d3ecb905edd4a878e3b4601fb1f9fbe16))
* A generic call signature declares its type parameters ([adde70c](https://github.com/glutinum-org/cli/commit/adde70c769e62f2a8669eff10debac24f8c4002f))
* An imported type is identified by its declaration ([d8ed49b](https://github.com/glutinum-org/cli/commit/d8ed49ba9f02fe58552110c7ed4fbf11fdffe379))
* A conditional collapses when its branches share a type ([d4aeb06](https://github.com/glutinum-org/cli/commit/d4aeb06d81c62f13e43a93656e9b036adc7de09a))
* An intersection F# cannot merge is inherited instead of erased ([659d420](https://github.com/glutinum-org/cli/commit/659d420bc9a7bae26be5fef89a92762056c6f8d2))
* An overload two others subsume is the one that resolves ([68ef1b5](https://github.com/glutinum-org/cli/commit/68ef1b576e0a97a0d8f0ffce1367510c120ec8e8))
* The companion module of a static member no longer shadows it ([6e1a85a](https://github.com/glutinum-org/cli/commit/6e1a85ac32de3f60132d7c0200cf63a67110b141))
* A `this` return uses the sanitized name of its declaration ([1948396](https://github.com/glutinum-org/cli/commit/1948396975cf630ab52ef6c0aef59d2546efb292))
* A tuple parameter is one argument, not several ([30139da](https://github.com/glutinum-org/cli/commit/30139daadb2636050427e63905e07e6b7325c438))
* Overloads F# cannot tell apart collapse into one ([f58b910](https://github.com/glutinum-org/cli/commit/f58b910b2c78b0c31facaf2f18e19f959ad0c643))
* A `$` in a type parameter name is sanitized ([6945168](https://github.com/glutinum-org/cli/commit/694516871c76d7c0d16612a52144716efb255ba1))
* A `keyof` without a key is `obj`, not a missing type ([1f9927a](https://github.com/glutinum-org/cli/commit/1f9927a0f8c80e4f037ee9254681ddc98214e514))
* A package without type declaration reports why ([9b28217](https://github.com/glutinum-org/cli/commit/9b28217d64b0bff81c9f5464240bf01349cb73ac))
* A type parameter nothing binds is erased to obj ([cc0dc26](https://github.com/glutinum-org/cli/commit/cc0dc2688070e0e9810b1ee0597d0a89fc3f191e))
* A type the checker elides is not a usable reference ([09c3ff9](https://github.com/glutinum-org/cli/commit/09c3ff99188e41b405a67ab7079d72775c393667))
* A constraint written the same way is forwarded to the re-export ([05ebca7](https://github.com/glutinum-org/cli/commit/05ebca7bacbbb06859ef27c061861bbf93cfdf7f))
* A mapped type copying every key of a type is that type ([3bc9b33](https://github.com/glutinum-org/cli/commit/3bc9b33abe1fb34d82ba6ff3457298e3d28d2044))
* The call of an `export =` object takes one overload per union case ([01c2b2b](https://github.com/glutinum-org/cli/commit/01c2b2bb40661e9c5fa36ed1fd2918713c0b2623))
* An interface constraining an argument type parameter gets `Create` ([eb6af6e](https://github.com/glutinum-org/cli/commit/eb6af6e34272e5166fc76e416393ad6fdc2644d9))
* TypeScript 6 regressions in indexed access, type literal id and keyof maps ([e9373c0](https://github.com/glutinum-org/cli/commit/e9373c0913c91c89e40a6ed091f910480cd50b2a))
* Build the web app against the netstandard2.1 converter ([0ec81fc](https://github.com/glutinum-org/cli/commit/0ec81fcbb599177f6706224df0b2bd3baf0f7ba4))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/9699a781e7f42d59a8e5ca71f3026a3911ae3d87..21b5bdf926daf6e2939b61a241861beb1a0623a6)</small></strong>

## 0.14.1 - 2026-09-20

### 🐞 Bug Fixes

* Use EasyBuild.Tools for release process and fix NPM released CLI ([9699a78](https://github.com/glutinum-org/cli/commit/9699a781e7f42d59a8e5ca71f3026a3911ae3d87))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/865f54ebdd8defd9b7f8e3f26e42bf563043372d..9699a781e7f42d59a8e5ca71f3026a3911ae3d87)</small></strong>

## 0.14.0 - 2026-09-19

### 🚀 Features

* Forward interface documentation to F# code ([e4c9598](https://github.com/glutinum-org/cli/commit/e4c9598c135a6cf12218ff95894326e657ffc78e))
* Unwrap methods with a string-literal first argument ([9afcfab](https://github.com/glutinum-org/cli/commit/9afcfabf5971c7611a3583fbe1eb67180c208e38))
* Forward namespace documentation to F# code ([d533e05](https://github.com/glutinum-org/cli/commit/d533e05d891a996dcd0b77997c11e7253658b448))
* Generate a concrete type when applying a generic type alias ([d4bcb96](https://github.com/glutinum-org/cli/commit/d4bcb96be9e2081149279ff39f7d5bd9a97e1463))
* Warn when the code is too long to report an issue ([3f1052a](https://github.com/glutinum-org/cli/commit/3f1052a23065fd0a4434056c50a6c27f048963a0))
* Generate a TypeScriptTaggedUnion for unions of tagged type literals ([4d0909d](https://github.com/glutinum-org/cli/commit/4d0909d4adbfa8eed8e8baa9edd1666e6e76b961))
* Forward documentation to generated classes ([8c33918](https://github.com/glutinum-org/cli/commit/8c339189c06ba8f33f7ba4a78192579a3773ffa3))
* Generate a `[<ParamObject>]` class for interfaces used as arguments ([2531649](https://github.com/glutinum-org/cli/commit/2531649418f64abb266d3797befeb30d5b444408))
* Generate constructor overloads for union properties of `[<ParamObject>]` classes ([f63f0f6](https://github.com/glutinum-org/cli/commit/f63f0f65a30127d8895c26bae649d530d1aa7eda))
* Generate bindings for a package and its dependencies ([39d98fd](https://github.com/glutinum-org/cli/commit/39d98fd50a34879302b198fbd755b724f817337a))
* Generate the target package as a module named after it ([3126f30](https://github.com/glutinum-org/cli/commit/3126f30563084f1a80713692018868f1fd87510e))
* Generate several packages in one file ([bb7ad21](https://github.com/glutinum-org/cli/commit/bb7ad21c39323723bc86e5b3a5889e133e5d6d04))
* A file made of an ambient module is that module ([84c248d](https://github.com/glutinum-org/cli/commit/84c248d5926d3e947ceb8fff73da08f3bc741642))
* Gather the `Exports` of the files of a package in one module ([1267114](https://github.com/glutinum-org/cli/commit/1267114da8996a3aa36a99aa4c0fb1529d83844d))
* Download the declaration files of a package from jsDelivr into a file system ([6787d5d](https://github.com/glutinum-org/cli/commit/6787d5d98154db4b6adb1c5cde7b51d5383a5e51))
* Generate the bindings of an npm package from the web app ([2a71612](https://github.com/glutinum-org/cli/commit/2a716122fabef7d9a45cf2c19f0d6dad3bfde5f4))
* Generate the DOM API from `@types/web` ([d4ee538](https://github.com/glutinum-org/cli/commit/d4ee53853f96b4dc83c4185715a0fb0bc615abb6))
* Reference the DOM and Node types from the Glutinum.Web and Glutinum.Node bindings ([4153298](https://github.com/glutinum-org/cli/commit/41532980f97d7aea0bb831d7ba202400bc898563))
* Delegates for callable types, iterable interfaces and defaulted type parameters ([6775a84](https://github.com/glutinum-org/cli/commit/6775a84d1a31c8ecf4e3aebb110725c8d31cb9df))
* Focus the package input when the mode is selected ([00827c1](https://github.com/glutinum-org/cli/commit/00827c114245adf983a6ee429d2f109c6a12ce04))
* One overload per case of a union parameter ([01dcad8](https://github.com/glutinum-org/cli/commit/01dcad887b2029e1faed0381c8696bf2aebd0498))
* Packages are modules of the `Glutinum` namespace ([b11533b](https://github.com/glutinum-org/cli/commit/b11533b452091b4f312cf44482a1b6756d1fdae7))
* Publish Glutinum.Web and Glutinum.Node from the repository ([e90f3dd](https://github.com/glutinum-org/cli/commit/e90f3ddb54c929c213d6af2c50ee2ecd9a221e92))
* Typed keys for `keyof` maps ([9f6e4b8](https://github.com/glutinum-org/cli/commit/9f6e4b8e41e230874240fd39ae7ed9f4be2488e4))
* Package globals at the package level and typed keys for functions ([b85805d](https://github.com/glutinum-org/cli/commit/b85805dfc7b166c7c0160e2afb06ab67872d5021))
* Typed listeners of the Node event emitter ([ea428f4](https://github.com/glutinum-org/cli/commit/ea428f41632137188d4ca7596b82667f1f1918f1))
* Conditional types resolved by the checker, the constraints and the known keys ([b135bd5](https://github.com/glutinum-org/cli/commit/b135bd50e549e00f7043cda368235528554c9039))
* Overloads through a generic union alias and a type parameter case ([109a3d1](https://github.com/glutinum-org/cli/commit/109a3d15e9d4eeee8f5f7d10dc6d7e318d68894a))
* A package subpath is an input ([32b5bc2](https://github.com/glutinum-org/cli/commit/32b5bc29584e03f85c0bb7a2986ca0cb63676a5d))
* --external references a package from its own binding ([7177391](https://github.com/glutinum-org/cli/commit/7177391d7d38c33f93fa238a489ad9577c553462))
* A property typed by a callable is a method ([b9d2984](https://github.com/glutinum-org/cli/commit/b9d29842ebf5ddd9937c5604020abd36ba414c19))
* Plain arguments where a union alias, a default or an option got in the way ([2517555](https://github.com/glutinum-org/cli/commit/2517555e42660c00c5ace5e5ddd47745d356b4ca))
* Arrays for readonly parameters, calls and values through the default import ([d359e77](https://github.com/glutinum-org/cli/commit/d359e776cf05a2dfa420467012bfc2acca1bb080))
* Infer constraints in conditional types and non-generic overloads of defaulted functions ([af408c6](https://github.com/glutinum-org/cli/commit/af408c6e79273e7e40aa0d5728a4f6bc678b3f1e))
* Mixed enums, variadic tuples, `this` parameters and assertion signatures ([0602097](https://github.com/glutinum-org/cli/commit/06020971729daac74c7f2fe284d90010cae5992d))
* The web app is a page of the documentation site ([2c577dc](https://github.com/glutinum-org/cli/commit/2c577dc5e7e19f9b2ad7620fda150eafd19e0c9e))
* `Glutinum.Types` is generated from the ES library files ([3197153](https://github.com/glutinum-org/cli/commit/31971538c26476615d1c90f9ae6fff57901f37da))
* `Date` and its constructor come from `Glutinum.Types` ([a55bb5f](https://github.com/glutinum-org/cli/commit/a55bb5f05cf21aa379eeb92fa7ba9f5343d23dbb))
* The type parameters of a method are declared ([4c79e16](https://github.com/glutinum-org/cli/commit/4c79e1677afea19071d2fd054195f4d4744dd1d7))
* The static side of `Number`, `String`, `Object`, `Symbol` and `Reflect` in `Glutinum.Types` ([120c2c0](https://github.com/glutinum-org/cli/commit/120c2c001008ff649846251f5c64c528aeeab903))

### 🐞 Bug Fixes

* Keep boolean literals in unions instead of dropping them ([0e1a3fb](https://github.com/glutinum-org/cli/commit/0e1a3fb3daab0286a5dd07e2bf1b7751c79d89ba))

    A union mixing a boolean literal with string literals is now represented
    as a `StringEnum` using `[<CompiledValue(...)>]` for the boolean case,
    and a union mixing a boolean literal with another primitive is
    represented
    as an erased union (`U2`).

    ```ts
    export type DevTool = false | 'eval'
    ```

    ```fs
    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type DevTool =
        | [<CompiledValue(false)>] False
        | eval
    ```
* Resolve template literal types to a StringEnum when possible ([3ba3335](https://github.com/glutinum-org/cli/commit/3ba33350fbb5c1be19177c5f8f514dbd64a374e5))
* Read numeric literal values from the TypeChecker ([22b2a53](https://github.com/glutinum-org/cli/commit/22b2a53c9c6dae3e117c158f53eaa9100294b5dc))
* Replace `$` and `/` in type and union case names ([482388c](https://github.com/glutinum-org/cli/commit/482388ca51a36bc9329702850f982988b7f06269))
* Don't merge a union of type literals into a single interface ([0c7d9ba](https://github.com/glutinum-org/cli/commit/0c7d9ba51b0acb63b8163fcd3b2e4ffc9614579e))
* Resolve enum member values via the TypeChecker ([8ecdd5f](https://github.com/glutinum-org/cli/commit/8ecdd5f58f2d0345bb23b9e88de04adb2a3b9366))
* Remove unecessary warning on the reader side ([c036674](https://github.com/glutinum-org/cli/commit/c0366740275ff9cec674b39a6be7d958b127c486))
* Resolve `ReturnType<this[...]>` ([5ccc8dd](https://github.com/glutinum-org/cli/commit/5ccc8ddbd75921de2aece807b3798653ef026e72))
* Resolve `Omit<_>` in interface heritage clause ([73c771f](https://github.com/glutinum-org/cli/commit/73c771f71b0b271c9f96281aa906b18eeea765ed))
* Generate an interface for callable type literals ([4ee01d2](https://github.com/glutinum-org/cli/commit/4ee01d2be21466424ee066afbedb1cfcb85f893b))
* Use TypeScript bundled with @ts-morph/bootstrap ([b9a890b](https://github.com/glutinum-org/cli/commit/b9a890b1d7bb9dec187111ee70bf0167283e525f))
* Generate an empty interface for empty enums ([35b20ff](https://github.com/glutinum-org/cli/commit/35b20ffa208d911d472a375e39108135c0b0a4c9))
* Remove stray quote after `<see>` in documentation links ([144ab05](https://github.com/glutinum-org/cli/commit/144ab05616443635836cb6abeb3df77ef4fbfdef))
* Support `@link` block tag in documentation ([874c1ff](https://github.com/glutinum-org/cli/commit/874c1ff848472199fa96ba01876551efe7116091))
* Support parenthesized and unsupported types in `keyof` ([7191505](https://github.com/glutinum-org/cli/commit/7191505600dfccc7a8566701b65b71ee1351e17c))
* Generate an interface for type aliases with unused type parameters ([9beaeed](https://github.com/glutinum-org/cli/commit/9beaeedddd8fb7b30ee61e83136702b5a787823b))
* Don't crash when `Exclude<_>` doesn't resolve to a union ([06db4bd](https://github.com/glutinum-org/cli/commit/06db4bd66bf1af72357758281d6fcafd26a28adc))
* Rename delegates generated for overloads with a function type argument ([754e323](https://github.com/glutinum-org/cli/commit/754e3239933e751fd2d33c6f9049335c8543715b))
* Rename intersection and `Omit<_>` types generated for overloads ([a8198e9](https://github.com/glutinum-org/cli/commit/a8198e970f99c06e9b55873345db9f72c245c685))
* Prevent infinite recursion on recursive `Partial<_>` ([7fd1d7c](https://github.com/glutinum-org/cli/commit/7fd1d7c062ec1bdfa0afae44b5e8eab48ddccb9d))
* Rename `Partial<_>` types generated for overloads ([caf5272](https://github.com/glutinum-org/cli/commit/caf527290002bb7b12eb195471e155bbd73528ac))
* Keep non-literal types in unions with string literals ([eba770b](https://github.com/glutinum-org/cli/commit/eba770b855f47cc14a4cfb5984a89e1e34aa357b))
* Keep non-literal types in unions with numeric literals ([827c843](https://github.com/glutinum-org/cli/commit/827c843a30ea04c1f65ae511d0816d5e6c7c9100))
* Support unions mixing string and numeric literals ([b4409e9](https://github.com/glutinum-org/cli/commit/b4409e988289c1cf9d1289a2153ab0a3f9b35606))
* Read `{@link}` at the start of `@returns` and `@throws` ([d7046f5](https://github.com/glutinum-org/cli/commit/d7046f595207cfff3decf49bc6a41d6444e66704))
* Resolve type alias applications to primitive types ([219a43e](https://github.com/glutinum-org/cli/commit/219a43e90674c45c811daa50e699016d6b4f028e))
* Keep sealed type parameters on type declarations and expose a specialized alias ([195b9da](https://github.com/glutinum-org/cli/commit/195b9da4f16f1fcfacb9c6424c90c435672308be))
* Read a single type union with a leading pipe as its type ([1576711](https://github.com/glutinum-org/cli/commit/1576711e265051d2b8a66e682376a8af3c3634d7))
* Prevent infinite recursion on recursive `Partial<_>` in a heritage clause ([6ce7d02](https://github.com/glutinum-org/cli/commit/6ce7d02eead668429f7276ddf1c7cf86edc61534))
* Generate namespaces declared with a dotted name ([bd1b428](https://github.com/glutinum-org/cli/commit/bd1b428a3e5e2a6f0ff5228ae7423d91652f1339))
* Don't wrap optional unions twice in `option` ([2a5d428](https://github.com/glutinum-org/cli/commit/2a5d4288ea234e8c56022f79e1d2de1a58899d15))
* Keep the parameters and return type of constructor types ([195dbe6](https://github.com/glutinum-org/cli/commit/195dbe60275c02b41a28e15c53ee2fc4a33152ba))
* Read properties created by mapped types ([0ce0de4](https://github.com/glutinum-org/cli/commit/0ce0de4bb868eba2e22c3027c229f38ce1a580bc))
* Declare type parameters on interfaces generated for object types ([253d433](https://github.com/glutinum-org/cli/commit/253d433eb3ac801c1fb5aa71ffee604e9a28d27f))
* Don't escape a name twice when it is used as a scope ([367efa5](https://github.com/glutinum-org/cli/commit/367efa5074662e814d0065c1e86b3783007c1600))
* Read `typeof` of a method as a function type ([cfeb4c5](https://github.com/glutinum-org/cli/commit/cfeb4c5a5c3ba53e886455006242e6a7d7193a53))
* Nest the type of an exported variable under a module named after it ([52d027f](https://github.com/glutinum-org/cli/commit/52d027f8252caf80baedb6f6d5a136cdeffbac92))
* Generate default type parameter aliases for type aliases ([dc9ed18](https://github.com/glutinum-org/cli/commit/dc9ed185831cacb28203f264ecf9f04d7f980856))
* Read the variables of an ambient namespace as exported ([b4dab8b](https://github.com/glutinum-org/cli/commit/b4dab8b32f63de545bae2b7bdd32c942b96e241e))
* Make `--all` work on packages like minimatch ([5d36589](https://github.com/glutinum-org/cli/commit/5d36589b8cb57e87daf92ddfeebc7ae9a2eedbef))
* Reference the declaration name of a renamed import ([9ab569b](https://github.com/glutinum-org/cli/commit/9ab569b2858c4b05bd149550cf607bd4ce6cbe4c))
* Read the members of an instantiated generic type from the checker ([ba59fdf](https://github.com/glutinum-org/cli/commit/ba59fdf438eed856f54c9cf74ccdd31140f9d11f))
* Generate valid constraints and delegates for generic declarations ([9c00a72](https://github.com/glutinum-org/cli/commit/9c00a729c75869af6495250bd75df0b1a28350d5))
* Generate a class for a subclass of an `Error` subclass ([8e3f65b](https://github.com/glutinum-org/cli/commit/8e3f65b2925ca73fb8400673d87e2764e7f29b36))
* Don't generate overloads F# can't tell apart ([bfc2475](https://github.com/glutinum-org/cli/commit/bfc24756904e719dcc62e4f3e1d12c084b5ac129))
* Resolve `Foo["bar"]` and export aliases through the checker ([26f30ae](https://github.com/glutinum-org/cli/commit/26f30ae005ead1bde4272c643ede03ad6b4bf75d))
* Expose the anonymous type of an optional alias under a `Value` module ([f90cf52](https://github.com/glutinum-org/cli/commit/f90cf52ec25c3c37b7cf1b67d1ff126b1610e40d))
* Don't clash a default export with a member of the same name ([2515e53](https://github.com/glutinum-org/cli/commit/2515e53829ffa250b758ae9bfc49605d021e6bad))
* Generate packages installed by pnpm ([5b3be4b](https://github.com/glutinum-org/cli/commit/5b3be4b53837376566ffc1c95bdea833e2d73b67))
* Drop nominal constraints and generate the remaining ts-morph constructs ([8a3674c](https://github.com/glutinum-org/cli/commit/8a3674c4ce9368e18607f766f00df52afc03f402))
* Generate the packages used by the Ionide extension ([8d1083e](https://github.com/glutinum-org/cli/commit/8d1083ee6db98e013ce8ba861fb064af3254d296))
* Generate `@ts-morph/bootstrap` without error ([72b156a](https://github.com/glutinum-org/cli/commit/72b156abd3fb8646f0b7ca43296d34f42bdae150))
* Generate `@types/node` without error ([9a6792e](https://github.com/glutinum-org/cli/commit/9a6792e3942a30cc46529f2fcaa84e2eaaa1b3ec))
* Only the properties of an intersection carry the enclosing type parameters ([6b08935](https://github.com/glutinum-org/cli/commit/6b0893511307f1d5467a395228047b4aa90654a1))
* Import an ambient module by its name and follow its `export =` ([925577f](https://github.com/glutinum-org/cli/commit/925577fa71adf760f74f991b1e3f4b8cbe239daa))
* Generate vite, vitest and @vitejs/plugin-react ([59aae06](https://github.com/glutinum-org/cli/commit/59aae06e0a8d63b0594fd78f3feb6f064158a7c2))
* Generate `@types/node` without warning ([b4064c2](https://github.com/glutinum-org/cli/commit/b4064c2008f31ba7bfd66aa128941a0cbd6c89f1))
* The members of an `export =` object are the exports of the module ([e6f331d](https://github.com/glutinum-org/cli/commit/e6f331d0ee34219478b65b7ce074d7d578820f69))
* Names and generics found by generating Playwright ([9df1aee](https://github.com/glutinum-org/cli/commit/9df1aee3f6a906a29bb365f49df6ae772196f138))
* A `void` alias property has no setter and constructors are distinct through aliases ([676df2f](https://github.com/glutinum-org/cli/commit/676df2f136680466472a8009bb6ead3af0947a62))
* An anonymous type identical to one of its scope takes its name ([3aa5613](https://github.com/glutinum-org/cli/commit/3aa56133337704342710141341d9b752d1d2444d))
* `Parameters<F>`, intrinsic string types, `NoInfer` and tuple rest parameters ([a23cb77](https://github.com/glutinum-org/cli/commit/a23cb7721937c76edde8634e2727f685106d8917))
* Generate date-fns, Chart.js, CodeMirror and ECharts ([761ebeb](https://github.com/glutinum-org/cli/commit/761ebebf32d076a808c03f5d071a5329c8b3d0f3))
* Generate express, luxon, leaflet, yaml, d3, three and rxjs ([f60b33c](https://github.com/glutinum-org/cli/commit/f60b33cc6a527e433b47fa2f1e818d7ef5441b61))
* `export =` and `export default class` are default imports ([effe9f0](https://github.com/glutinum-org/cli/commit/effe9f06aec7463ae7d62ca190549c1c056fac45))
* A property declared by several members of an intersection keeps its type ([40ff6b8](https://github.com/glutinum-org/cli/commit/40ff6b8a464d633ca24c3120c3a4018c2af5dfe6))
* Signatures copied from another file, synthesized signatures and Partial aliases ([4621e8f](https://github.com/glutinum-org/cli/commit/4621e8f26206bac5879bfccb79e7fdae0fa9f42a))
* The type parameters of a one-parameter function type are their default ([c1175a1](https://github.com/glutinum-org/cli/commit/c1175a12c2e64c324d8418e54e5b5d7802ba6719))
* The members of an `export =` object go through the default import ([152d3f2](https://github.com/glutinum-org/cli/commit/152d3f28df0ad095cc5176ff7ea7b3937f43a78c))
* `Partial`, `Omit` and `Exclude` written by the checker are expanded ([5bf78c8](https://github.com/glutinum-org/cli/commit/5bf78c8540c45e7ded322f8ca9ef64923541d508))
* A variable without a type annotation has the type of its initializer ([f6b5404](https://github.com/glutinum-org/cli/commit/f6b5404bea3aa6182fe97c8be47d913c5dc7dc3b))
* Renamed local exports and classes that are not exported ([b79494d](https://github.com/glutinum-org/cli/commit/b79494d12d1550d8f8ab09f23bc1aaa587200237))
* No solution folder shares a name with a project ([420b976](https://github.com/glutinum-org/cli/commit/420b9761e7d8ad41b548349bda2d500fd71d524e))
* The generated bindings are written formatted ([7c7d588](https://github.com/glutinum-org/cli/commit/7c7d588b0717aaa317a4db15c36071991792239b))
* Every generated binding is formatted, not only the one under src ([17764a8](https://github.com/glutinum-org/cli/commit/17764a85a92b04a6dcb032efe7fcb773cf052877))

<strong><small>[View changes on Github](https://github.com/glutinum-org/cli/compare/24210b74ed4fac16d7c232d822ede822c7a2c38b..865f54ebdd8defd9b7f8e3f26e42bf563043372d)</small></strong>

## 0.13.0

### 🐞 Bug Fixes

* Fix: Generate a concrete version of interface with constrained/default type parameters ([24210b7](https://github.com/glutinum-org/cli/commit/24210b74ed4fac16d7c232d822ede822c7a2c38b))

    ```ts
    declare interface Options {}

    declare interface User<T extends Options = Options> {}
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type User<'T when 'T :> Options> =
        interface end

    type User =
        User<Options>
    ```

    Fix #211

* Add support for `+`, `~` and `""` (empty strings) in string enum literals ([73c5803](https://github.com/glutinum-org/cli/commit/73c5803b3f8d6f088afbace9a4f50ae2fbd83234))

    ```ts
    type ClauseCombinator = '' | '>' | '+' | '~' | '>='
    ```

    ```fs
    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type ClauseCombinator =
        | [<CompiledName("")>] _EMPTY_
        | ``>``
        | [<CompiledName("+")>] _PLUS_
        | ``~``
        | ``>=``
    ```

* Alias empty literal string enum case to `Empty` ([903ac33](https://github.com/glutinum-org/cli/commit/903ac33abc292e5c7cdbe3afe8a23ce877daf839))

    ```ts
    type DevToolPosition = 'eval-' | '';
    ```

    ```fs
    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type DevToolPosition =
        | ``eval-``
        | [<CompiledName("")>] Empty
    ```

    Fix #206

* Transform Documentation for class and methods ([c69e79b](https://github.com/glutinum-org/cli/commit/c69e79b5bd705262cf05303cda56fa0a6c9d603d))

    ```ts
    /**
     * Represents a type which can release resources, such
     * as event listening or a timer.
     */
    declare class Disposable {
        /**
         * Dispose this object.
         */
        dispose(): any;
    }
    ```

    ```fs
    /// <summary>
    /// Represents a type which can release resources, such
    /// as event listening or a timer.
    /// </summary>
    [<AllowNullLiteral>]
    [<Interface>]
    type Disposable =
        /// <summary>
        /// Dispose this object.
        /// </summary>
        abstract member dispose: unit -> obj
    ```

    Fix #196

* Make generated delegate inherit the generic from their parent ([55d66ae](https://github.com/glutinum-org/cli/commit/55d66ae0db77cf626b1f0f2d18e380be116bb4b0))

    ```ts
    interface Thenable<R> {}

    declare function funcA<R>(task: (progress: any, data: any) =>
    Thenable<R>): Thenable<R>;
    ```

    ```fs
    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("funcA", "REPLACE_ME_WITH_MODULE_NAME")>]
        static member funcA<'R> (task: Exports.funcA.task<'R>) :
    Thenable<'R> = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type Thenable<'R> =
        interface end

    module Exports =

        module funcA =

            type task<'R> =
                delegate of progress: obj * data: obj -> Thenable<'R>
    ```

* Enum value in signature should be alias to their type directly ([2227bab](https://github.com/glutinum-org/cli/commit/2227bab3b03180965347a67c0a8b1f4e8fac5d53))
* Mangle generated types due to overload resolution (mainly for TypeLiterals, Records, etc.) ([b22c85c](https://github.com/glutinum-org/cli/commit/b22c85c1eecc37a0d8cd0b342dd36bb17e279fed))

    ```ts
    export interface TelemetryLogger {
        logError(eventName: string, data?: Record<string, any>): void;
        logError(error: Error, data?: Record<string, any>): void;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type TelemetryLogger =
        abstract member logError: eventName: string * ?data:
    TelemetryLogger.logError.data -> unit
        abstract member logError: error: Exception * ?data:
    TelemetryLogger.logError.data_1 -> unit

    module TelemetryLogger =

        module logError =

            [<AllowNullLiteral>]
            [<Interface>]
            type data =
                [<EmitIndexer>]
                abstract member Item: key: string -> obj with get, set

            [<AllowNullLiteral>]
            [<Interface>]
            type data_1 =
                [<EmitIndexer>]
                abstract member Item: key: string -> obj with get, set
    ```

    Notice how each overload as its dedicated "data" type generated

* Generate a concrete version of `TaskProvider<T extends Task = Task>` ([b0c15ef](https://github.com/glutinum-org/cli/commit/b0c15ef073f3ef2366f4441c5c877bc0bdc244cd))

    ```ts
    export class Type2<A = string> {}
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type Type2<'A> =
        interface end

    type Type2 =
        Type2<string>
    ```

* Use `AbstractClass` to represent class extending `Error` from ES5 module ([5142edc](https://github.com/glutinum-org/cli/commit/5142edc4d760f0fb8cd3f25ef52b07990458642f))

    ```ts
    export class CancellationError extends Error {
        constructor();
    }
    ```

    ```fs
    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("CancellationError", "REPLACE_ME_WITH_MODULE_NAME");
    EmitConstructor>]
        static member CancellationError () : CancellationError = nativeOnly

    [<AllowNullLiteral>]
    [<AbstractClass>]
    type CancellationError =
        inherit Exception
    ```

* Remove duplicates from Generics generated from TypeLiteral ([5541a34](https://github.com/glutinum-org/cli/commit/5541a341c23ed9aaa0cb86e4c0105dfafe3754c2))
* Re-work how workspace exports their function/variable declaration ([fada073](https://github.com/glutinum-org/cli/commit/fada073b541bd72c5481850ba010b960b3b8a079))

    We are now using `abstract member` with `Emit` instead of static member

    ```ts
    declare module 'vscode' {
        export const version: string;
    }
    ```

    ```fs
    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<ImportAll("REPLACE_ME_WITH_MODULE_NAME")>]
        static member inline vscode_
            with get () : vscode.Exports =
                nativeOnly

    module vscode =

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Emit("$0.version")>]
            abstract member version: string
    ```

* Resolve type parameter when it is attached to the signature instead of the member ([63d5b05](https://github.com/glutinum-org/cli/commit/63d5b053384d2afb3df39a4ca7167068bf14229f))

    ```ts
    declare class Test {
        parseArg?: <T>(value: string, previous: T) => T;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type Test =
        abstract member parseArg: Test.parseArg<'T> option with get, set

    module Test =

        type parseArg<'T> =
            delegate of value: string * previous: 'T -> 'T
    ```

    Note: The generated code is invalid because 'T definition is missing on
    `Test` type but this can be improved later. And user can more easily fix
    the code with the new version

* Alias functions with `...args` in signature as `System.Delegate` ([30c9fe2](https://github.com/glutinum-org/cli/commit/30c9fe29f0a50b4f4588aaa7c9d9a95b64b647cb))

    ```ts
    export class Commander {
        action(fn: (...args: any[]) => Promise<void>);
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type Commander =
        abstract member action: fn: System.Delegate -> unit
    ```

* Respect `readonly` property when defining type literal ([8d89cbe](https://github.com/glutinum-org/cli/commit/8d89cbeb15457085f95f50c484f9b777eba3b9d0))

    ```ts
    export declare const settings: {
        readonly enable: boolean;
    }
    ```

    ```fs
    module Exports =

        [<Global>]
        [<AllowNullLiteral>]
        type settings
            [<ParamObject; Emit("$0")>]
            (
                enable: bool
            ) =

            member val enable : bool = nativeOnly with get
    ```

    Fix #179

* Forward generics to the generated types when transforming a `TypeLiteral` ([e0039f4](https://github.com/glutinum-org/cli/commit/e0039f4b43737324b6cf7b056e85d046e4b7bf02))

    ```ts
    export type Callback<Param, AtomType> = (event: {
        atom: AtomType;
    }) => void;
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type Callback<'Param, 'AtomType> =
        [<Emit("$0($1...)")>]
        abstract member Invoke: event: Callback.event<'AtomType> -> unit

    module Callback =

        [<Global>]
        [<AllowNullLiteral>]
        type event<'AtomType>
            [<ParamObject; Emit("$0")>]
            (
                atom: 'AtomType
            ) =

            member val atom : 'AtomType = nativeOnly with get, set
    ```

    Fix #148

* If a tuple is empty generate `obj` (we don't have an equivalent to empty tuple in F#) ([ea1c0ce](https://github.com/glutinum-org/cli/commit/ea1c0ce2fa67e820edcfba66da57d66222618de9))

    ```ts
    type MyType = []
    ```

    ```fs
    type MyType =
        obj
    ```

* Support `@deprecated` with a multiline comment ([82766ab](https://github.com/glutinum-org/cli/commit/82766ab3737a9c0b24f4999133790c3dbbb1d00d))
* Prevent infinite loop on recursive type ([092b4f7](https://github.com/glutinum-org/cli/commit/092b4f7111783ce2631ef464a2c2b3b0ca0a3a98))

    ```ts
    export interface DiagnosticCollection {
        forEach(callback: (collection: DiagnosticCollection) => any): void;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type DiagnosticCollection =
        abstract member forEach: callback: (DiagnosticCollection -> obj) -> unit
    ```

### 🚀 Features

* Detect generic resulting in sealed type ([229a893](https://github.com/glutinum-org/cli/commit/229a893d161c81129874980ed40c84cab8f7b0a8))

    ```ts
    export function showInformationMessage<T extends string>() : T | number;
    ```

    ```fs
    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("showInformationMessage", "REPLACE_ME_WITH_MODULE_NAME")>]
        static member showInformationMessage () : U2<string, float> =
    nativeOnly
    ```

    Without this feature, we would resolve `<'T when 'T :> string>` which is
    not valid in F# because `:> string` is a sealed type and can only
    resolved to `string`

* Add support for additional Fable.Core.JS types (#172) ([01fa782](https://github.com/glutinum-org/cli/commit/01fa7828d9058ca23cec7d19691163926430d910))

    * `Int8Array`
    * `Uint8ClampedArray`
    * `Int16Array`
    * `Uint16Array`
    * `Int32Array`
    * `Uint32Array`
    * `Float32Array`
    * `Float64Array`

## 0.12.0

### 🚀 Features

* Add basic support for `Readonly<T>` ([20dab77](https://github.com/glutinum-org/cli/commit/20dab778db50f4529c7c641da8e8e51463b00eef))

    ```ts
    export interface TerminalOptions {
        prefix: string
    }

    export type ReadonlyTerminalOptions = Readonly<TerminalOptions>
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type TerminalOptions =
        abstract member prefix: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type ReadonlyTerminalOptions =
        abstract member prefix: string with get
    ```

* Make `Partial<T>` support more robust ([b7e9030](https://github.com/glutinum-org/cli/commit/b7e90308e4986429df8389fcb215a03d09c2f7da))

    * Support literal types:

        ```ts
        export type TodoPreview = Partial<{
            title: string;
            description: string;
        }>;
        ```

        ```fs
        [<AllowNullLiteral>]
        [<Interface>]
        type TodoPreview =
            abstract member title: string option with get, set
            abstract member description: string option with get, set
        ```

    * Support intersection

        ```ts
        interface Todo {
            title: string;
        }

        interface TodoExtra {
            author: string;
        }

        export type TodoPreview = Partial<Todo & TodoExtra>;
        ```

        ```fs
        [<AllowNullLiteral>]
        [<Interface>]
        type Todo =
            abstract member title: string with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type TodoExtra =
            abstract member author: string with get, set

        [<AllowNullLiteral>]
        [<Interface>]
        type TodoPreview =
            abstract member title: string option with get, set
            abstract member author: string option with get, set
        ```

* Add support for `Iterable` type ([12ad780](https://github.com/glutinum-org/cli/commit/12ad780b6050dc54eeb288859c2f7aec30551aaa))

    Iterable can be detect if a type `implements Iterable<...>` or if a TypeLiteral has a `[Symbol.iterator]()` method signature.

    For `[Symbol.iterator]()`, we also support auto detection of the type looking at the `next.value` signature type.

    ```ts
    export declare class DataTransfer implements Iterable<string> {
        [Symbol.iterator](): IterableIterator<string>
    }

    export type MyIterable = {
        [Symbol.iterator](): {
            next(): {
                done: boolean;
                value: number;
            };
            return(): {
                done: boolean;
            };
        };
    };
    ```

    ```fs
    <AllowNullLiteral>]
    [<Interface>]
    type DataTransfer =
        inherit Iterable<string>

    [<AllowNullLiteral>]
    [<Interface>]
    type MyIterable =
        inherit Iterable<float>
    ```

* Add support for `Omit<Type, Keys>` ([3e00942](https://github.com/glutinum-org/cli/commit/3e009427578702cbc0863b0be80003e4eec8d2f4))

    ```ts
    export interface Todo {
        title: string;
        description: string;
        completed: boolean;
        createdAt: number;
    }

    export type TodoPreview = Omit<Todo, "description">;
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type Todo =
        abstract member title: string with get, set
        abstract member description: string with get, set
        abstract member completed: bool with get, set
        abstract member createdAt: float with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type TodoPreview =
        abstract member title: string with get, set
        abstract member completed: bool with get, set
        abstract member createdAt: float with get, set
    ```

### 🐞 Bug Fixes

* Support single case out of `Exclude<UnionType, ExcludedMembers>` ([7b8a7c0](https://github.com/glutinum-org/cli/commit/7b8a7c029f873df20678fef644617b39f5b7de07))

    ```ts
    export type NumberB = Exclude<1 | 2, 2>;

    export type PrimitiveResult = Exclude<"a" | "b", "a">;
    ```

    ```fs
    [<RequireQualifiedAccess>]
    type NumberB =
        | ``1`` = 1

    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type PrimitiveResult =
        | b
    ```

* Type constraint should not be generated when the type is a "return type" ([73d6cd7](https://github.com/glutinum-org/cli/commit/73d6cd734fd815508d29c9e430727db1ecc45d6b))

    ```ts
    class A {}

    class User<T extends A = A> {}
    ```

    ```fs
    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("User", "REPLACE_ME_WITH_MODULE_NAME"); EmitConstructor>]
        static member User<'T when 'T :> A> () : User<'T> = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type A =
        interface end

    [<AllowNullLiteral>]
    [<Interface>]
    type User<'T when 'T :> A> =
        interface end
    ```

## 0.11.0

### 🚀 Features

* Add support for `ThisParameterType` ([dba7588](https://github.com/glutinum-org/cli/commit/dba758860fabb533a408a08ff7f137c88d79db2d))

    ```ts
    declare function toHex(this: number): string;
    declare function numberToString(n: ThisParameterType<typeof toHex>): string;
    ```

    ```fs
    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("toHex", "REPLACE_ME_WITH_MODULE_NAME")>]
        static member toHex (this: float) : string = nativeOnly
        [<Import("numberToString", "REPLACE_ME_WITH_MODULE_NAME")>]
        static member numberToString (n: float) : string = nativeOnly
    ```

* Alias `Error` to `Exception` ([a5078c8](https://github.com/glutinum-org/cli/commit/a5078c8e9060c43848c3074f9745fcc8a7c1ed11))

    ```ts
    export type T = Error
    ```

    ```fs
    type T =
        Exception
    ```

* Use `ReadonlyArray` from `Glutinum.Types` ([205b596](https://github.com/glutinum-org/cli/commit/205b59603b97bd8a9b5b114381988a7d3b3181a9))

    ```ts
    export type T = ReadonlyArray<number>
    ```

    ```fs
    // You need to add Glutinum.Types NuGet package to your project
    open Glutinum.Types

    type T =
        ReadonlyArray<float>
    ```

* Add support for `ReturnType` ([6075659](https://github.com/glutinum-org/cli/commit/6075659dac8d88bf037537fad6c7328ea9218704))

    ```ts
    export type T1 = ReturnType<any>;
    export type T2 = ReturnType<(s: string) => void>;
    export type T3 = ReturnType<<T extends U, U extends number[]>() => T>;
    ```

    ```fs
    type T1 =
        obj

    type T2 =
        unit

    type T3 =
        ResizeArray<float>
    ```

* Transform `FunctionType` to delegate if there are 2 or more parameters ([b7150a7](https://github.com/glutinum-org/cli/commit/b7150a77683760d366aa774161d8508781fedd79))

    ```ts
    export interface MyObject<A,B, NotNeeded> {
        upper: (s : string) => string;
        random: (min: number, max: number) => number;
        foo: (min: A, max: B) => B;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type MyObject<'A, 'B, 'NotNeeded> =
        abstract member upper: (string -> string) with get, set
        abstract member random: MyObject.random with get, set
        abstract member foo: MyObject.foo<'A, 'B> with get, set

    module MyObject =

        type random =
            delegate of min: float * max: float -> float

        type foo<'A, 'B> =
            delegate of min: 'A * max: 'B -> 'B
    ```

* Add support for `ReadonlyArray` and it's equivalent `readonly T[]` ([a24335b](https://github.com/glutinum-org/cli/commit/a24335bdd1342dafa41586b72b82c65642ab3b97))

    ```ts
    export type Standard = ReadonlyArray<number>

    export type Alias = readonly number[];
    ```

    ```fs
    type ReadonlyArray<'T> = JS.ReadonlyArray<'T>

    type Standard =
        ReadonlyArray<float>

    type Alias =
        ReadonlyArray<float>
    ```

* Support piping CLI output to a file ([14ba216](https://github.com/glutinum-org/cli/commit/14ba2163fa2e6bd4b7d695deed4d84db46f9480e))
* Add replacement for `Function` to `System.Action` ([23ef41f](https://github.com/glutinum-org/cli/commit/23ef41fc7e03bd45e11da60a6ff1bae9a206c535))

    ```ts
    interface sharedEvents {
        getEventState: Function
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type sharedEvents =
        abstract member getEventState: Action with get, set
    ```

* Remove warning when seeing `ConstructorType` + keep in the output TypeAlias that we don't know how to handle ([60a0f83](https://github.com/glutinum-org/cli/commit/60a0f8368e1a8f357e7b3fa214369d543180f9ed))
* Improve reader error message to include the caller file + use the name of the `SyntaxKind` instead of its numeric value ([54913da](https://github.com/glutinum-org/cli/commit/54913da8887cc04e2e025a71edc1dc9baeb69fa3))

### 🐞 Bug Fixes

* Make Reader error reporter support node without a source file attached to them ([190ea17](https://github.com/glutinum-org/cli/commit/190ea170f7f1b3208c25c6dc8098d97728b2bba3))
* `IndexSignature` decorated with `readonly` should not generate a `setter` ([5cb91ef](https://github.com/glutinum-org/cli/commit/5cb91ef86db0a9695c4d7a1e22d394e756e94b1b))

    ```ts
    export interface MyType {
        readonly [n: number]: string;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type MyType =
        [<EmitIndexer>]
        abstract member Item: n: float -> string with get
    ```

* Improve support for `ConstructorType` ([d4512a9](https://github.com/glutinum-org/cli/commit/d4512a968374eaa57bb00053dab45f912771c4be))

    ```ts
    type Simple = new(config?: string) => number;

    type WitGeneric<T> = new(config?: string) => T;
    ```

    ```fs
    type Simple =
        obj

    [<Erase>]
    type WitGeneric<'T> =
        | WitGeneric of 'T

        member inline this.Value =
            let (WitGeneric output) = this
            output
    ```

* Allows interface to be printed as type with generics ([f63db34](https://github.com/glutinum-org/cli/commit/f63db3433aab8293bb8ea15bbebfaaafb94463a5))
* Open statement from `open Glutinum.Types` to `open Glutinum.Types.TypeScript` ([7325d86](https://github.com/glutinum-org/cli/commit/7325d86ca0b0ecdb0c7e725b003fdb9a576bb7d7))
* Sanitise the `scopeName` when generating additional types ([0f5228b](https://github.com/glutinum-org/cli/commit/0f5228baef81bdf1c3edf73fbcd7379820eeb566))

    *Note how `params` is escaped*

    ```ts
    export interface Test {
        callback: ((params: {
            table: string;
        }) => void)
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type Test =
        abstract member callback: (Test.callback.``params`` -> unit) with get, set

    module Test =

        module callback =

            [<Global>]
            [<AllowNullLiteral>]
            type ``params``
                [<ParamObject; Emit("$0")>]
                (
                    table: string
                ) =

                member val table : string = nativeOnly with get, set
    ```

* Don’t add a space if `XmlDocLine` is empty ([f1be351](https://github.com/glutinum-org/cli/commit/f1be351391a5d907d4b082a6c8be637c73c4b464))
* Supports generics for `ThisType` ([886d8a5](https://github.com/glutinum-org/cli/commit/886d8a530b81a779f640a58b77a50d42cd066990))

    ```ts
    export interface MyObject<T> {
        instance: () => this;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type MyObject<'T> =
        abstract member instance: (unit -> MyObject<'T>) with get, set
    ```

* Add `option` when printing F# `Function` if the parameter is marked as optional ([8be3190](https://github.com/glutinum-org/cli/commit/8be3190f5cd442c5d502fc2163e4406b0d213718))

    ```ts
    interface AlertStatic {
      alert: (
        title: string,
        message?: string
      ) => void;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type AlertStatic =
        abstract member alert: (string -> string option -> unit) with get, set
    ```

* Use `@ts-morph/bootstrap` to setup TypeScript for CLI usage ([8521fc6](https://github.com/glutinum-org/cli/commit/8521fc644ceb8f997bc197ef15769156858806e8))
* Remove debug log ([9567a12](https://github.com/glutinum-org/cli/commit/9567a1247ed32e7529fa304b1d886263c25e9ac0))
* Don't emit warning when seeing an `EmptyStatement` ([85bb658](https://github.com/glutinum-org/cli/commit/85bb65875757414dec40f2d167f295e890656f6c))

    Empty statement happens when a `;` is used in a place where it is not needed

    ```ts
    ;
    ```

    or

    ```ts
    interface sharedEvents {
        getEventState: Function
    };
    ```

* Prevent error reporter to crash if the parent node is `undefined` ([bf0cb8f](https://github.com/glutinum-org/cli/commit/bf0cb8f2211f70b272861ee83cc8360e4fdc5a7d))
* Add support for combination `keyof typeof` ([a0babc8](https://github.com/glutinum-org/cli/commit/a0babc89cd345d103a7e94014429aa6dabb4f1d2))

    ```ts
    export enum ColorsEnum {
        white = '#ffffff',
        black = '#000000',
    }

    export type Colors = keyof typeof ColorsEnum;
    ```

    ```fs
    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type ColorsEnum =
        | [<CompiledName("#ffffff")>] white
        | [<CompiledName("#000000")>] black

    [<RequireQualifiedAccess>]
    [<StringEnum(CaseRules.None)>]
    type Colors =
        | white
        | black
    ```

* Support for union using `Array` interface ([1a35d4c](https://github.com/glutinum-org/cli/commit/1a35d4c9d8b96d530c513b63c820da92c660174b))

    ```ts
    export type NumberOrNumberArray = number | Array<number>
    ```

    ```fs
    type NumberOrNumberArray =
        U2<float, ResizeArray<float>>
    ```

* Add support for literal enums with `@`, `<`, `>`, ` ` (space) ([883829c](https://github.com/glutinum-org/cli/commit/883829c647a40ec883a6a40586b833c57b0e4bc6))
* Support resolving name when deconstructing a parameter ([04a82dc](https://github.com/glutinum-org/cli/commit/04a82dccc6663e823d4701447bb4b543a0e1a77c))

    ```ts
    export interface LogOptions {
        prefix: string;
    }

    export interface Context {
        indentationLevel: number;
    }

    declare class Signature {
        toText({ indentationLevel }: Context, data : string, {prefix }?: LogOptions): string;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type LogOptions =
        abstract member prefix: string with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Context =
        abstract member indentationLevel: float with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Signature =
        abstract member toText: arg0: Context * data: string * ?arg2: LogOptions -> string
    ```

## 0.10.0

### 🚀 Features

* Merge duplicated `types` and `module` ([acf4571](https://github.com/glutinum-org/cli/commit/acf45717dc0b950e79d5c0f2123f112aa3da5fe3))

    Interfaces exemple:

    ```ts
    export interface PointGroupOptions {
        size: number;
    }

    export interface PointGroupOptions {
        label: string;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type PointGroupOptions =
        abstract member size: float with get, set
        abstract member label: string with get, set
    ```

    Modules example:

    ```ts
    export module Log {

        export interface Options {
            prefix: string
        }

        export interface Options {
            suffix: string
        }
    }

    export module Log {

        export function log() : void;

        export interface Options {
            level: number
        }
    }
    ```

    ```fs
    module Log =

        [<AllowNullLiteral>]
        [<Interface>]
        type Options =
            abstract member prefix: string with get, set
            abstract member suffix: string with get, set
            abstract member level: float with get, set

        [<AbstractClass>]
        [<Erase>]
        type Exports =
            [<Emit("$0.log($1...)")>]
            abstract member log: unit -> unit
    ```

* Add `Partial<T>` supports + add `typeMemory` access for later reference ([38eb08e](https://github.com/glutinum-org/cli/commit/38eb08ee26f7cf946aceda4aad5c50a1946c3a18))

    ```ts
    export interface PointGroupOptions {
        dotSize: number;
    }

    export interface Options extends Partial<PointGroupOptions> {
        minDistance?: number;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type PointGroupOptions =
        abstract member dotSize: float with get, set

    [<AllowNullLiteral>]
    [<Interface>]
    type Options =
        abstract member minDistance: float option with get, set
        abstract member dotSize: float option with get, set
    ```

### 🐞 Bug Fixes

* Generate constructor when a class is exported as `default` ([8e60ee7](https://github.com/glutinum-org/cli/commit/8e60ee765ccd30ef7dfd3057c07c7a09b18f0606))
* Do not include `this` argument when generating signature of a `FunctionType` ([dd86e28](https://github.com/glutinum-org/cli/commit/dd86e282fda872f98d485c7a5f54ddecf7eacd66))

## 0.9.0

### 🚀 Features

* Improve detection of StandardLibrary types like `Promise`, `Boolean` and add supports for `RegExp` via a type alias ([bd97580](https://github.com/glutinum-org/cli/commit/bd975809a7d884e35ac6f19967148e3bc7418f02))
* Add support for `TemplateLiteralType` ([e75209f](https://github.com/glutinum-org/cli/commit/e75209f538de5056b00e6fa677a1ab7252b01074))
* Add supports for `TypeAliasDeclaration` when used as a returned type ([cd58d28](https://github.com/glutinum-org/cli/commit/cd58d28fb0caab0ccada9d8d2809e1a24ce538a8))
* Add supports for `Record<A,B>` when used as a returned type ([b705f37](https://github.com/glutinum-org/cli/commit/b705f372811f1204209e97f62ad7fd40f9139087))
* Add supports for `IntersectionType` when used as a type signature ([9d12fce](https://github.com/glutinum-org/cli/commit/9d12fcede395414f4630e5ee41f8399d227a28ee))
* During transformation phase accumulate errors and warnings in memory, so they can be reported in the web tool ([7548317](https://github.com/glutinum-org/cli/commit/7548317cd1a7ce40e4990704b2f556f0c13b156e))
* Add support for `LiteralType` (aka literal values used as types) ([2cce022](https://github.com/glutinum-org/cli/commit/2cce022d9327ff098d4ad49d6d1a9839d5d18e0d))
* Add support for `Record<A,B>` ([1a94129](https://github.com/glutinum-org/cli/commit/1a941296384f3a5509c4486caa66cd4d074f1fbf))
* Add support for `ConditionalType` ([6279137](https://github.com/glutinum-org/cli/commit/6279137c315c0dfa3505db53f3400b672eaf958d))
* Add supports for generics constraints ([b1dff0e](https://github.com/glutinum-org/cli/commit/b1dff0e12f105a3dbdb510892702de00407548ff))

### 🐞 Bug Fixes

* Improve `TypeReference` supports when inside of an Union especially when dealing with `TypeParameters` ([cc99bab](https://github.com/glutinum-org/cli/commit/cc99bab60f370c29a4d35e31260e5cbec5630e03))
* If an argument is decorated with `?` and `undefined` or `null` remove the option type ([a413d14](https://github.com/glutinum-org/cli/commit/a413d14af55a3946b02fd886b4a46980afab17dd))
* Use `REPLACE_ME_WITH_MODULE_NAME` everywhere instead of `module` ([1c78943](https://github.com/glutinum-org/cli/commit/1c789431d09cdfcab3568701d75b08bdcead4b83))
* Supports `TypeQuery` against `FunctionType` ([8fd0e35](https://github.com/glutinum-org/cli/commit/8fd0e35188958c8ea003a3a4d1ce07ddc4c59824))
* Don't generate constraints for `Function` as this is not supported by F# ([e3a573d](https://github.com/glutinum-org/cli/commit/e3a573d224088cf1ac82f2552a5fa68d0084d566))
* Sanitize `ModuleDeclaration` name + generates only 1 `exports` property per `ModuleDeclaration` ([8d40f9f](https://github.com/glutinum-org/cli/commit/8d40f9f343cb98e9a7b52530ddb2c012b419ee09))

## 0.8.0

### 🚀 Features

* Add supports for split get/set declaration field ([fa6128f](https://github.com/glutinum-org/cli/commit/fa6128f46761a24864b6a364b92ed38dafdb2148))
* Add support for `HeritageClauses` on classes ([70c6e11](https://github.com/glutinum-org/cli/commit/70c6e116069c6fcaa9a73585d2e95653e89c5752))
* Add support for `HeritageClauses` on interfaces ([046bccd](https://github.com/glutinum-org/cli/commit/046bccd2c791e16b18f0df76c9a820cf6da6219a))
* Improve `Exports` generation to use `abstract` when the exports is not at the top level ([6fb991c](https://github.com/glutinum-org/cli/commit/6fb991c0815cc5882d14749635248bd885083b64))
* Support transforming `Partial<T>` types ([9b01819](https://github.com/glutinum-org/cli/commit/9b018198870a39e1c10b5c20dcfa7679dbb75859))

### 🐞 Bug Fixes

* Don't crash when handling a type which resolves to `Partial<unknown>` ([0b91986](https://github.com/glutinum-org/cli/commit/0b919869a278a0b1aea5068899de1b21a87a8338))

## 0.7.0 - 2024-07-01

### 🚀 Features

* Generate an interface instead of an erased union when handling an union of type literal
* Add support for `@throws` in TSDoc
* Add TSDoc support for TypeAlias
* Add support for TSDoc `typeParam` + add support for TSDoc on constructors, variables, methodSignature

### 🐞 Bug Fixes

* Apply union type optimisation on return type
* Support typeAlias exporting a single typeParameters: `type PluginFunc<T> = T;`
* If a property is decorated with `?` and `undefined` or `null` only wrap it inside a single option
* Handle `symbol` correctly to not emit a warning because of an unsupported kind
* Generate a normal interface if a type literal has an `IndexSignature`

## 0.6.0 - 2024-05-08

### 🚀 Features

* Support IntersectionType with UnionType of TypeLiteral
* Replace `"module"` placeholder with `"REPLACE_ME_WITH_MODULE_NAME"`
* Add support for `NamedTuple`

### 🐞 Bug Fixes

* If no constructor is defined on an exported class generate a default one
* Don't crash when encountering a `TypeQuery` against a module declaration
* String enum containing a dot should be escaped
* Allow resolution of `keyOf` as the return type of interface property
* Don't assume that a node processed by `keyof` is always an interface, instead read it as standard node
* Fix `@glutinum/cli` to include `fable_modules` in the output

## 0.5.0 - 2024-05-08

### Fixed

* Transform `Promise` to `JS.Promise` (by @nojaf) ([GH-33](https://github.com/glutinum-org/cli/pull/33))
* Transform `Uint8Array` to `JS.Uint8Array`
* Optional argument of F# Method are prefixed with `?` instead of suffixing them with `option`
* Sanitize names coming from TypeScript by removing surrounding quotes (`"`, `'`)
* String enums containing a `-` should be escaped with backtick ([GH-44](https://github.com/glutinum-org/cli/issues/44))
* String enums starting with a number should be escaped with backtick ([GH-43](https://github.com/glutinum-org/cli/issues/43))
* Optional interface properties should be transform into `'T option`
* Don't indent module name when printing the F# code
* When leaving `module` scope, indent the printer memory
* Don't crash when flattening a union

    ```ts
    export type LatLngTuple = [number, number, number?];

    export type LatLngExpression = string | LatLngTuple;
    ```

    ```fs
    type LatLngTuple = float * float * float option

    type LatLngExpression =
        U2<string, LatLngTuple>
    ```

* Prevent infite loop when a class has a reference to a union type which reference the class itself

    ```ts
    export declare class MyClass {
        contains(otherBoundsOrLatLng: MyUnion | string): boolean;
    }

    export type MyUnion = MyClass | string;
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type MyClass =
        abstract member contains: otherBoundsOrLatLng: U2<MyUnion, string> -> bool

    type MyUnion =
        U2<MyClass, string>
    ```

* Don't generate `U1` if an union is resolved to a single type

    ```ts
    export type ColorInfo = number | false;
    ```

    ```fs
    // We can't represent false in F#
    type ColorInfo = float
    ```

### Added

* Add support for `MethodSignature` on interface ([GH-28](https://github.com/glutinum-org/cli/issues/28))
* Ignore `ExportAssignment` as we don't know what to do with it yet
* Add support for literal type alias ([GH-45](https://github.com/glutinum-org/cli/issues/45))

    ```ts
    type Mode = "auto";
    type Rank1 = 1;
    type Trusty = true;
    type Falsy = false;
    type PiValue = 3.14;
    ```

* Add support for `ThisType` ([GH-13](https://github.com/glutinum-org/cli/issues/13))
* Add support for `FunctionType` when used as a type

    ```ts
    export interface MyObject {
        instance: () => this;
        log: (a : Boolean, b : number) => this;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    type MyObject =
        abstract member instance: (unit -> MyObject) with get, set
        abstract member log: (bool -> float -> MyObject) with get, set
    ```

* Add support for `TupleType`
* Add support for `TypeLiteral`

    ```ts
    type Animal = {
        name: string;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    type Animal =
        abstract member name: string with get, set
    ```

* Add support for `IntersectionType`

    ```ts
    interface ErrorHandling {
        success: boolean;
        error?: string;
    }

    interface ArtworksData {
        artworks: string[];
    }

    type ArtworksResponse = ArtworksData & ErrorHandling;
    ```

    ```fs
    [<AllowNullLiteral>]
    type ErrorHandling =
        abstract member success: bool with get, set
        abstract member error: string option with get, set

    [<AllowNullLiteral>]
    type ArtworksData =
        abstract member artworks: ResizeArray<string> with get, set

    [<AllowNullLiteral>]
    type ArtworksResponse =
        abstract member artworks: ResizeArray<string> with get, set
        abstract member success: bool with get, set
        abstract member error: string option with get, set
    ```

* Add support for argument spread operator ([GH-57](https://github.com/glutinum-org/cli/issues/57))
* Add support for `{ new (...args: any): any}` (`ConstructSignaure`) ([GH-59](https://github.com/glutinum-org/cli/issues/59))
* Add support for `static member` on classes ([GH-60](https://github.com/glutinum-org/cli/issues/60))

    ```ts
    export class Class {
        static methodA(): void;

        static methodB(arg1 : string, arg2: string): void;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type Class =
        static member inline methodA () =
            emitJsExpr () $$"""
    import { Class } from "module";
    Class.methodA()"""
        static member inline methodB (arg1: string, arg2: string) =
            emitJsExpr (arg1, arg2) $$"""
    import { Class } from "module";
    Class.methodB($0, $1)"""
    ```

* Add support for more primitive `TypeQuery` (`Any`, `String`, `Number`, `Bool`, `Any`, `Unit`)
* Add support for `TypeQuery` on a class declaration
* Add support for `propertyDeclaration` on a class declaration

    ```ts
    declare class Fuse {
        public version: string
    }

    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type Fuse =
        abstract member version: string with get, set
    ```

    Works also for static properties

    ```ts
    declare class Fuse {
        public static version: string
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type Fuse =
        static member inline version
            with get () : string =
                emitJsExpr () $$"""
    import { Fuse } from "module";
    Fuse.version"""
            and set (value: string) =
                emitJsExpr (value) $$"""
    import { Fuse } from "module";
    Fuse.version = $0"""
    ```

* Supports private static property

    ```ts
    export declare class SettingsContainer {
        static #privateField;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type SettingsContainer =
        static member inline private ``#privateField``
            with get () : unit =
                emitJsExpr () $$"""
    import { SettingsContainer } from "module";
    SettingsContainer.#privateField"""
            and set (value: unit) =
                emitJsExpr (value) $$"""
    import { SettingsContainer } from "module";
    SettingsContainer.#privateField = $0"""
    ```

* Add support for optional type

    ```ts
    export type LatLngTuple = [number, number, number?];
    ```

    ```fs
    type LatLngTuple = float * float * float option
    ```

* Add support for `readonly` TypeOperator

    ```ts
    export type ReadonlyArray<T> = readonly T[];
    ```

    ```fs
    type ReadonlyArray<'T> = ResizeArray<'T>
    ```

* Optimise `IntersectionType` inside of `TypeArguments`

    ```ts
    export type RecordEntryObject = {
        v: string
        n: number
    }

    export type RecordEntryArrayItem = ReadonlyArray<
        RecordEntryObject & { i: number }
    >
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type RecordEntryObject =
        abstract member v: string with get, set
        abstract member n: float with get, set

    type RecordEntryArrayItem =
        ResizeArray<RecordEntryArrayItem.ReadonlyArray.ReturnType>

    module RecordEntryArrayItem =

        module ReadonlyArray =

            [<AllowNullLiteral>]
            [<Interface>]
            type ReturnType =
                abstract member v: string with get, set
                abstract member n: float with get, set
                abstract member i: float with get, set
    ```

* Add support for default export assignment
* Add support for `object` type alias

        ```ts
        export type MyObject = object;
        ```

        ```fs
        type MyObject = obj
        ```
* Add support for converting tsdoc to xml doc comments

### Changed

* Replace `Boolean` with `bool`
* Map `Date` type to `JS.Date` ([GH-48](https://github.com/glutinum-org/cli/issues/48))
* Decorate all interface with `[<Interface>]` attribute this is to ensure they are erased at runtime even if they only have `static member` attached to them
* Private field are not exposed in the F# code, because F# interface doesn't support them

    ```ts
    export declare class SettingsContainer {
        #privateField;
    }
    ```

    ```fs
    [<AllowNullLiteral>]
    [<Interface>]
    type SettingsContainer =
        interface end
    ```

* Don't crash on unsupported syntax, instead we log the warning and continue the process. If needed, we default to `obj`

## 0.4.0 - 2024-01-08

### Changed

* Improve unsupported syntax error message to provide more context information ([GH-26](https://github.com/glutinum-org/cli/pull/26))

## 0.3.1 - 2024-01-02

### Fixed

* Respect CLI arguments casing ([GH-23](https://github.com/glutinum-org/cli/issues/23))

## 0.3.0 - 2024-01-01

### Changed

* Rework a bit the logged information

### Fixed

* Support TypeReference with generics

## 0.2.0 - 2023-12-30

### Added

* Basic CLI interface (help, version, options)
* Ability to write the output to a file (use `--out-file <file>`)

### Fixed

* Map `Date` type to `DateTime`
* Makes `typescript` part of the dependencies and not devDependencies

## 0.1.0 - 2023-12-29

### Added

* Initial release
