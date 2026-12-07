export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface GenericAssertions<R> { toBe(expected: unknown): R; }

type FunctionAssertions = {
  /**
   * Retries the callback until it passes.
   */
  toPass(options?: { timeout?: number }): Promise<void>;
};

type Named = { name: string; toBe(expected: string): void };

type Callable = { (value: string): void; label: string };

type SpecificMatchers<R, T> =
  T extends Page ? PageAssertions & FunctionAssertions :
  T extends Locator ? GenericAssertions<R> & Named & Callable :
  GenericAssertions<R> & FunctionAssertions;

type MakeMatchers<R, T> = {
  not: MakeMatchers<R, T>;
} & SpecificMatchers<R, T>;

export function expect<T = unknown>(actual: T): MakeMatchers<void, T>;
