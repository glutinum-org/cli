export declare function fire<T = any>(title: string): Promise<Awaited<T>>;
export declare function load<T>(p: Promise<T>): Awaited<Promise<T>>;
