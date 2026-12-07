export interface A {
    on(a: string): void;
    on?(a: number): void;
    off?(a: string): void;
    off(a: number): void;
}
