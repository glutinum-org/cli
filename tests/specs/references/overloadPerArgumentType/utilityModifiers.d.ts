export interface Page { url(): string; }
export interface PageAssertions {
  toHaveURL(url: string): void;
  title: string;
  readonly timeout: number;
  retries?: number;
  toPass?(): void;
}
export interface ValueAssertions {
  toBe(expected: unknown): void;
  message?: string;
}

type Matchers<T> = T extends Page ? PageAssertions : ValueAssertions;

type Mutable<T> = { -readonly [K in keyof T]: T[K] };

type SoftMatchers<T> = { soft: true } & (T extends Page
  ? Required<PageAssertions> & Partial<Page>
  : Readonly<ValueAssertions>);

export declare function expectPartial<T>(actual: T): Partial<Matchers<T>>;
export declare function expectRequired<T>(actual: T): Required<Matchers<T>>;
export declare function expectReadonly<T>(actual: T): Readonly<Matchers<T>>;
export declare function expectMutable<T>(actual: T): Mutable<Matchers<T>>;
export declare function expectSoft<T>(actual: T): SoftMatchers<T>;
