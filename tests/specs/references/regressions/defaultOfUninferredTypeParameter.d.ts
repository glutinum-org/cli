export interface Response<T = any> { data: T; status: number }
export interface ResponseDefault { readonly __default: true }
type Result<T, R> = R extends ResponseDefault ? Response<T> : R;
export declare class Client {
    get<T = any, R = ResponseDefault>(url: string): Promise<Result<T, R>>;
    get2<T = any>(url: string): Promise<Result<T, ResponseDefault>>;
}
