export interface Options {
    title: string;
    description?: string;
    readonly retries?: number;
    validate?(): boolean;
    run(): void;
}

export type RequiredOptions = Required<Options>;

export interface Holder {
    options: Required<Options>;
}
