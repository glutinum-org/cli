interface Options {
    tag: string;
}
type Level = "debug" | "info";
declare enum Color {
    Red,
    Green,
}
declare class Client {
    constructor(options: Options);
    level: Level;
    static create(): Client;
}
interface Box<T> {
    value: T;
}
declare function configure(options: Options, color: Color): Client;

export { Options as ClientOptions, Level as LogLevel, Color as Palette, Client as HttpClient, Box as Container, configure };
