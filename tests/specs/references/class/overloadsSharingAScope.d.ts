export interface Events { load: string; zoom: number }
export declare class Map {
    once(): Promise<{ type: "a" | "b" } & Object>;
    once(type: keyof Events): this;
}
