export interface Emitter {
    on?(event: "close", listener: () => void): void;
    on?(event: "data", listener: (chunk: string) => void): void;
    get?<T>(key: string): T;
    one?(a: string): void;
}

export type Frozen = Readonly<Emitter>;

export type Picked = Pick<Readonly<Emitter>, "on" | "get">;

export type Omitted = Omit<Readonly<Emitter>, "get">;
