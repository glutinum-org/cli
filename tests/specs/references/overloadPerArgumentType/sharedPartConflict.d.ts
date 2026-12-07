export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions {
  toHaveURL(url: string): Promise<void>;
  toBe(expected: string): Promise<void>;
}
export interface GenericAssertions<R> {
  toBe(expected: unknown): R;
  toBeDefined(): R;
}

type Named<R> = { name: R; toBeDefined(): R };

type SpecificMatchers<R, T> =
  T extends Page ? PageAssertions & Pick<GenericAssertions<R>, 'toBe'> :
  T extends Locator ? Named<R> & Pick<GenericAssertions<R>, 'toBeDefined'> :
  GenericAssertions<R>;

type MakeMatchers<R, T> = {
  not: MakeMatchers<R, T>;
} & SpecificMatchers<R, T>;

export function expect<T = unknown>(actual: T): MakeMatchers<void, T>;
