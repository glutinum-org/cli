export type Getter<TValue> = <TTValue = TValue>() => TTValue;
export type Handler = <T>(body: T) => void;
export type Reducer<S> = <A extends string = string>(state: S, action: A) => S;
export type Mapper<T> = <U>(value: T) => U;
export type Factory = <U>() => U;
export type Combine = <U>(a: string, b: number) => U;
export type Wrap = <U>(value: string) => Promise<U>;
export interface Cell<TValue> {
    getValue: Getter<TValue>;
    on: Handler;
    reduce: Reducer<TValue>;
    convert: (make: <U>(value: TValue) => U) => void;
}
