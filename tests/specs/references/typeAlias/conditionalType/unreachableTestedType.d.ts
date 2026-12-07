export interface Element { id: string; }
export interface InputElement extends Element { value: string; }
export interface ElementAssertions { toHaveId(id: string): void; }
export interface InputAssertions { toHaveValue(value: string): void; }
export interface ValueAssertions { toBe(expected: unknown): void; }

type Matchers<T> =
  T extends Element ? ElementAssertions :
  T extends InputElement ? InputAssertions :
  ValueAssertions;

export interface Expect {
  check<T>(actual: T): Matchers<T>;
}
