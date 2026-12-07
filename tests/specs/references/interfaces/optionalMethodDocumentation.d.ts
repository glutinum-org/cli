export interface A {
    /**
     * Listen to the close event
     */
    on?(event: "close", listener: () => void): void;
    /**
     * Listen to the data event
     * @deprecated use `read`
     */
    on?(event: "data", listener: (chunk: string) => void): void;
    /**
     * Get a value
     */
    get?<T>(key: string): T;
}
