export interface InOptions { in: string; }
export interface Options { silent?: boolean; }
export type Result<O> = O extends InOptions ? string[] : Date[];
export declare function eachDay<O extends Options | InOptions | undefined = undefined>(interval: number, options: O): Result<O>;
