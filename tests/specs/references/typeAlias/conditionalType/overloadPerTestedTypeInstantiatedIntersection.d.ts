export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface LocatorAssertions { toBeVisible(): Promise<void>; }
export interface GenericAssertions { toBe(expected: unknown): void; }
type Matchers<T> =
  T extends Page ? PageAssertions :
  T extends Locator ? LocatorAssertions :
  GenericAssertions;
type Make<T, Ext> = { ext: Ext } & Matchers<T>;
export type Expect<Ext = {}> = { <T>(actual: T): Make<T, Ext>; };
export interface Mine { mine: string }
export type MyExpect = Expect<Mine> & { extra: string };
type Indirect<X> = Expect<X>;
export type MyIndirect = Indirect<Mine> & { extra: string };
