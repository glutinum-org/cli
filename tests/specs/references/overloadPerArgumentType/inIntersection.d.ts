export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface LocatorAssertions { toBeVisible(): Promise<void>; }
export interface GenericAssertions<R> { toBe(expected: unknown): R; }
export interface AsymmetricMatchers { any(sample: unknown): unknown; }

type SpecificMatchers<R, T> =
  T extends Page ? PageAssertions :
  T extends Locator ? LocatorAssertions :
  GenericAssertions<R>;

type MakeMatchers<R, T, ExtendedMatchers> = {
  not: MakeMatchers<R, T, ExtendedMatchers>;
} & SpecificMatchers<R, T>;

export type Expect<ExtendedMatchers = {}> = {
  <T = unknown>(actual: T, message?: string): MakeMatchers<void, T, ExtendedMatchers>;
} & AsymmetricMatchers;

export const expect: Expect;
