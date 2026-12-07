import { Matchers } from "./matchers";

declare function expect<T>(actual: T): Matchers<T>;
declare function parse(text: string): number;
declare function parse(text: string, radix: number): number;
declare function hidden(): void;

interface Options {
    tag: string;
}

declare class Client {
    constructor(options: Options);
    send(): void;
}

export { expect as check, parse as parseNumber, Options as ClientOptions, Client as HttpClient };
export { format as formatValue } from "./matchers";
export * from "./format";
