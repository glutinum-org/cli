export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface LocatorAssertions { toBeVisible(): Promise<void>; }
export interface GenericAssertions<R> {
  /**
   * Compares with `Object.is`.
   */
  toBe(expected: unknown): R;
  /**
   * Ensures the value is not `undefined`.
   */
  toBeDefined(): R;
  toEqual(expected: unknown): R;
}

export interface Matchers<R, T> {}
type AllowedGenericMatchers<R, T> = Matchers<R, T> & Pick<GenericAssertions<R>, 'toBe' | 'toBeDefined'>;

type SpecificMatchers<R, T> =
  T extends Page ? PageAssertions & AllowedGenericMatchers<R, T> :
  T extends Locator ? LocatorAssertions & AllowedGenericMatchers<R, T> :
  GenericAssertions<R>;

type MakeMatchers<R, T> = {
  not: MakeMatchers<R, T>;
  resolves: MakeMatchers<Promise<R>, T>;
} & SpecificMatchers<R, T>;

export function expect<T = unknown>(actual: T): MakeMatchers<void, T>;
