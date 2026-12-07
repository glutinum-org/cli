interface Page { url(): string; }
interface PageAssertions { toHaveURL(url: string): void; }
interface ValueAssertions { toBe(expected: unknown): void; }

type Matchers<T> = T extends Page ? PageAssertions : ValueAssertions;

declare function expect<T>(actual: T): Matchers<T>;

export { expect as check, Page };
