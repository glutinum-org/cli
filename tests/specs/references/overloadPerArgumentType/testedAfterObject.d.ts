export interface Page { url(): string; }
export interface ObjectAssertions { toHaveProperty(name: string): void; }
export interface PageAssertions { toHaveURL(url: string): void; }
export interface ValueAssertions { toBe(expected: unknown): void; }

type Matchers<T> =
  T extends object ? ObjectAssertions :
  T extends Page ? PageAssertions :
  ValueAssertions;

export declare function expect<T>(actual: T): Matchers<T>;
