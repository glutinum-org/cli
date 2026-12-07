export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface LocatorAssertions { toBeVisible(): Promise<void>; }
export interface GenericAssertions { toBe(expected: unknown): void; }

type Matchers<T> =
  T extends Page ? PageAssertions :
  T extends Locator ? LocatorAssertions :
  GenericAssertions;


export interface Holder {
  tools: { expect<T>(actual: T): Matchers<T> };
}

export type Tools = Holder["tools"];

export type Returned = ReturnType<() => { expect<T>(actual: T): Matchers<T> }>;
