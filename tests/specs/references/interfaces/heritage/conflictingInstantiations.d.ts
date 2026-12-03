export interface Schema<Output> {
    parse(data: unknown): Output;
}
export interface StringSchema<Input> extends Schema<Input> {
    minLength: number;
}
export interface MiniType<T> extends Schema<T> {
    check(value: T): boolean;
}
export interface MiniString<T> extends MiniType<T>, StringSchema<string> {
    trim(): MiniString<T>;
}
