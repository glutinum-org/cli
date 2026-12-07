export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface LocatorAssertions { toBeVisible(): Promise<void>; }
export interface GenericAssertions<R> { toBe(expected: unknown): R; }

type SpecificMatchers<R, T> =
  T extends Page ? PageAssertions :
  T extends Locator ? LocatorAssertions :
  GenericAssertions<R>;

type MakeMatchers<R, T, Ext> = {
  not: MakeMatchers<R, T, Ext>;
  resolves: MakeMatchers<Promise<R>, T, Ext>;
  rejects: MakeMatchers<Promise<R>, any, Ext>;
  extra: Ext;
  count: number;
} & SpecificMatchers<R, T>;

export interface Expect<Ext = {}> {
  <T = unknown>(actual: T, message?: string): MakeMatchers<void, T, Ext>;
  soft<T = unknown>(actual: T, message?: string): MakeMatchers<void, T, Ext>;
  poll<T = unknown>(actual: T, message?: string): MakeMatchers<Promise<void>, T, Ext>;
}
export interface Other {
  expect<T = unknown>(actual: T): MakeMatchers<void, T, {}>;
}
export const expect: Expect;
