export interface Store<T> {
    get(key: string): T;
    on(event: "set", listener: (value: T) => void): void;
    on(event: "clear", listener: () => void): void;
    map<U>(mapper: (value: T) => U): U;
}

export type OfString = Partial<Store<string>>;

export type Generic<T> = Partial<Store<T>>;

export interface Extended extends Partial<Store<number>> {
    name: string;
}
