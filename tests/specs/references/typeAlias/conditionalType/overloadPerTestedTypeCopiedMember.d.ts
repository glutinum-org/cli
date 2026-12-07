export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface LocatorAssertions { toBeVisible(): Promise<void>; }
export interface GenericAssertions { toBe(expected: unknown): void; }
type Matchers<T> =
  T extends Page ? PageAssertions :
  T extends Locator ? LocatorAssertions :
  GenericAssertions;
export interface Expect {
  check<T>(actual: T): Matchers<T>;
  name: string;
}
export type Extended = Expect & { extra: string };
export type Picked = Pick<Expect, "check">;
export type Omitted = Omit<Expect, "name">;
declare namespace statics {
  function expect<T>(actual: T): Matchers<T>;
}
type StaticType = typeof statics;
export interface Api extends StaticType { other: string }
