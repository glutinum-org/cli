export interface Callable {
    (value: number): string;
    [key: string]: any;
    url(): string;
}

export type P = Partial<Callable>;
