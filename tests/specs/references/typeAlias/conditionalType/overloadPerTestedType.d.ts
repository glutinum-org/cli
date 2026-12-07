export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface LocatorAssertions { toBeVisible(): Promise<void>; }
export interface GenericAssertions<R> { toBe(expected: unknown): R; }

type SpecificMatchers<R, T> =
  T extends Page ? PageAssertions :
  T extends Locator ? LocatorAssertions :
  GenericAssertions<R>;
type AllMatchers<R, T> = PageAssertions & LocatorAssertions & GenericAssertions<R>;
type IfAny<T, Y, N> = 0 extends (1 & T) ? Y : N;

type MakeMatchers<R, T> = {
  not: MakeMatchers<R, T>;
} & IfAny<T, AllMatchers<R, T>, SpecificMatchers<R, T>>;

export type Expect = {
  <T = unknown>(actual: T, message?: string): MakeMatchers<void, T>;
};
export const expect: Expect;
