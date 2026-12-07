export interface Emitter {
    on(a: string): void;
    on(a: number): void;
    union(a: string | number): void;
    emit(event: "close", code: number): boolean;
}

export type P = Partial<Emitter>;
