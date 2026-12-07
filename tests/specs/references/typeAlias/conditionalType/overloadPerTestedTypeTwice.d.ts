export interface Page { a: string }
export interface A1 { toA(): void }
export interface Generic { toBe(): void }
type M<T> = { extra: number } & (T extends Page ? A1 : Generic);
export interface E {
  expect<T>(actual: T): M<T>;
  expect<T>(actual: T, flag: boolean | string): M<T>;
}
