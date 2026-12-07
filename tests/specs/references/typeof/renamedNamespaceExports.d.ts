declare namespace assertions {
    function expect(actual: string): void;
    function over(value: string): void;
    function over(value: number): string;
    const version: number;
    let retries: number;
    export { expect as check, over as overloaded, version as currentVersion, retries as maxRetries };
}

export type Picked = Pick<typeof assertions, "check" | "overloaded" | "currentVersion" | "maxRetries">;

export interface Heritage extends Pick<typeof assertions, "check" | "currentVersion"> {
    extra: string;
}

export declare const all: typeof assertions;
