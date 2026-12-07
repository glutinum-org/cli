export interface Page { a: string }
export interface A1<R> { toA(): R }
export interface Generic<R> { toBe(): R }
type M<T, R> = { not: M<T, R>; value: R; } & (T extends Page ? A1<R> : Generic<R>);
export interface E<X> {
  expect<T>(actual: T): M<T, X>;
  generic<T, U>(actual: T, other: U): M<T, U>;
}
export declare function f<T, U>(actual: T, other: U): M<T, U>;
