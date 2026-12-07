export interface A {
    on?(a: string): void;
    on?(a: number): void;
    union?(a: string | number): void;
    gen?<T>(value: T): T;
    req(): void;
}
