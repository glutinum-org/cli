declare function expect(actual: string): void;
declare function parse(text: string): number;
declare function parse(text: string, radix: number): number;
declare function format(value: number): string;
declare function both(): void;
declare function twice(): void;

export declare function direct(): void;

export { expect as assert, parse as parseNumber, format, both, both as bothRenamed, twice as first, twice as second };
