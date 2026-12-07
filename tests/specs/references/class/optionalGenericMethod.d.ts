export declare class Store<T> {
    get?<U>(key: string): U;
    find?(key: string): T;
    on?(event: "set", listener: (value: T) => void): void;
    on?(event: "clear"): void;
    static create?<U>(value: U): U;
}
