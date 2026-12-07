export interface Hooks {
    setup?(): void;
    teardown(): void;
}

export declare class Base implements Hooks {
    setup?(): void;
    teardown(): void;
}

export declare class Derived extends Base {
    setup(): void;
    extra?(a: number): void;
}
