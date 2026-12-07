export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface LocatorAssertions { toBeVisible(): Promise<void>; }

type Common<R, Ext> = {
  toBe(expected: unknown): R;
  self: MakeMatchers<R, Page, Ext>;
  extra: Ext;
};

type Marker = { marker: string };

type SpecificMatchers<R, T, Ext> =
  T extends Page ? PageAssertions & Common<R, Ext> & Marker :
  T extends Locator ? LocatorAssertions & Common<R, Ext> & Marker :
  Common<R, Ext>;

type MakeMatchers<R, T, Ext> = {
  not: MakeMatchers<R, T, Ext>;
  resolves: MakeMatchers<Promise<R>, T, Ext>;
} & SpecificMatchers<R, T, Ext>;

export interface Expect<Ext = {}> {
  <T = unknown>(actual: T): MakeMatchers<void, T, Ext>;
}
