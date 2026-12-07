interface Page { url(): string; }
interface PageAssertions { toHaveURL(url: string): void; }
interface ValueAssertions { toBe(expected: unknown): void; }

type Matchers<T> = T extends Page ? PageAssertions : ValueAssertions;

declare function formatImpl(value: number): string;

export { Page, Matchers, formatImpl as format };
