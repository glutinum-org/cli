export interface Expect {
    toBe(value: unknown): void;
}
export declare const expect: (actual: unknown) => Expect;
export declare function defineConfig(config: { timeout: number }): void;
declare const test: { only(title: string): void };
export default test;
