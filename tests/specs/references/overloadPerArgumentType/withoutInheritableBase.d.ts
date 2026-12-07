export interface Page { url(): string; }
export interface Locator { click(): Promise<void>; }
export interface Other { x: number }
export declare class MyError extends Error { code: number; }
export declare class Klass { run(): void; }
type M<T> = { not: M<T>; } & (T extends Page ? Promise<void> : T extends Locator ? MyError : T extends Other ? Klass : Map<string, number>);
export declare function expect<T>(actual: T): M<T>;
