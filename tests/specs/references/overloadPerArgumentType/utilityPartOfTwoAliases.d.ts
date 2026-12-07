export interface Page { url(): string; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface GenericAssertions<R> {
  toBe(expected: unknown): R;
  toBeDefined(): R;
  toEqual(expected: unknown): R;
}

type Matchers<R, T> = {
  not: Matchers<R, T>;
  resolves: Matchers<Promise<R>, T>;
} & (T extends Page ? PageAssertions & Pick<GenericAssertions<R>, 'toBe' | 'toBeDefined'> : GenericAssertions<R>);

type SoftMatchers<R, T> = {
  soft: true;
} & (T extends Page
  ? PageAssertions & Pick<GenericAssertions<R>, 'toBe' | 'toBeDefined'> & Partial<Page> & Record<'tag', string>
  : GenericAssertions<R>);

export function expect<T = unknown>(actual: T): Matchers<void, T>;
export function expectSoft<T = unknown>(actual: T): SoftMatchers<void, T>;
