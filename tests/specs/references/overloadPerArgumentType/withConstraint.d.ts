export interface Page { url(): string; }
export interface page { url2(): string; }
export interface PageAssertions { toHaveURL(url: string): Promise<void>; }
export interface GenericAssertions { toBe(expected: unknown): void; }
type M<T> = { not: M<T>; } & (T extends Page ? PageAssertions : T extends page ? PageAssertions : GenericAssertions);
export declare function a<T extends string | number>(actual: T): M<T>;
export declare function b<T extends { x: number }>(actual: T): M<T>;
export declare function c<T extends Page[]>(actual: T): M<T>;
export declare function d<T extends Record<string, Page>>(actual: T): M<T>;
