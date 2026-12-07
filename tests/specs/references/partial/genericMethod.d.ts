export interface Box {
    gen<T>(value: T): T;
}

export type P = Partial<Box>;
