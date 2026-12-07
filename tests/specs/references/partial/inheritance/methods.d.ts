export interface Page {
    url(): string;
    title: string;
    on(a: string): void;
    on(a: number): void;
    gen<T>(value: T): T;
}

export interface Draft extends Partial<Page> {
    id: number;
}
