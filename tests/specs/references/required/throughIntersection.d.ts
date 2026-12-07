export interface Options<T> {
    value?: T;
    label: string;
    readonly tag?: string;
    reset?(): void;
}

type Mutable<T> = { -readonly [K in keyof T]: T[K] };
type Frozen<T> = { +readonly [K in keyof T]: T[K] };
type Optional<T> = { [K in keyof T]?: T[K] };

export type Config = Required<Options<string>> & { extra: number };
export type MutableConfig = Mutable<Options<string>> & { extra: number };
export type FrozenConfig = Frozen<Options<string>> & { extra: number };
export type OptionalConfig = Optional<Options<string>> & { extra: number };
export type PartialConfig = Partial<Options<string>> & { extra: number };
export type ReadonlyConfig = Readonly<Options<string>> & { extra: number };
