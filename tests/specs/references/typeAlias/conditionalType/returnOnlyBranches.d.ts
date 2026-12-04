export interface InOptions {
    in: string;
}

export interface Options {
    silent?: boolean;
}

export type Result<O> = O extends InOptions ? string[] : Date[];

export declare function eachDay<O extends Options | InOptions | undefined = undefined>(interval: number, options?: O): Result<O>;

export declare function parse<Raw extends boolean = false>(text: string, raw?: Raw): Raw extends true ? string : number;

export interface Store {
    first<O extends Options = Options>(options?: O): O extends { items: Array<infer T> } ? T : Date;
}
