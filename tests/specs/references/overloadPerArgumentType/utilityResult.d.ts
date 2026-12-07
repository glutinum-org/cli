export interface Page { url(): string; }
export interface PageAssertions {
  toHaveURL(url: string): void;
  toHaveTitle(title: string): void;
}
export interface ValueAssertions {
  toBe(expected: unknown): void;
  toEqual(expected: unknown): void;
}

type Matchers<T> = T extends Page ? PageAssertions : ValueAssertions;

export declare function expect<T>(actual: T): Partial<Matchers<T>>;
export declare function expectWithout<T>(actual: T): Omit<Matchers<T>, 'toHaveTitle' | 'toEqual'>;
export declare function expectRecord<T>(actual: T): Record<'first' | 'second', Matchers<T>>;
export declare function expectIndexed<T>(actual: T): Record<string, Matchers<T>>;
export declare function expectLists<T>(actual: T): Record<'first' | 'second', Array<Matchers<T>>>;
