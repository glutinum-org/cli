export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface LocatorAssertions { toBeVisible(): Promise<void>; }
export interface GenericAssertions { toBe(expected: unknown): void; }

type Matchers<T> =
  T extends Page ? PageAssertions :
  T extends Locator ? LocatorAssertions :
  GenericAssertions;

export type Check<Options> = <T>(actual: T, options: Options) => Matchers<T>;

export interface Checks {
  readonly check: <T>(actual: T) => Matchers<T>;
  readonly withOptions: Check<string>;
  writable: <T>(actual: T) => Matchers<T>;
  writableAlias: Check<number>;
  optional?: <T>(actual: T) => Matchers<T>;
  register(callback: <T>(actual: T) => Matchers<T>): void;
}

export declare class Checker<Options> {
  check: <T>(actual: T) => Matchers<T>;
  withOptions: Check<Options>;
  static create: <T>(actual: T) => Matchers<T>;
}
