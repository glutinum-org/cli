export interface ElementAssertions { toBeVisible(): void; }
export interface DateAssertions { toBeToday(): void; }
export interface ValueAssertions { toBe(expected: unknown): void; }

type Matchers<T> =
  T extends HTMLElement ? ElementAssertions :
  T extends Date ? DateAssertions :
  ValueAssertions;

export declare function expect<T>(actual: T): Matchers<T>;
