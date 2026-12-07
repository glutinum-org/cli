export interface Page { url(): string; }
export interface PageAssertions { toHaveURL(url: string): void; }
export interface GenericAssertions<R> { toBe(expected: unknown): R; }
export interface Overloaded { on(event: "open"): void; on(event: "close"): void; }
export interface Other { other: string; }
export declare class Locator { click(): void; }
export declare class TimeoutError extends Error { timeout: number; }
export interface Callback { (value: string): void; }
export type Options = { tag: string };
