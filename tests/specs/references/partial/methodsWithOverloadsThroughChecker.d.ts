export interface Emitter {
    on(event: "close", listener: () => void): void;
    on(event: "data", listener: (chunk: string) => void): void;
    get<T>(key: string): T;
    emit(event: string): boolean;
}

export interface Named {
    name: string;
}

export type Picked = Partial<Pick<Emitter, "on" | "get">>;

export type Intersected = Partial<Emitter & Named>;

export type Frozen = Readonly<Partial<Emitter>>;
