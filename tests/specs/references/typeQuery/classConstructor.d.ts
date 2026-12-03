export declare class AxiosError extends Error {
  constructor(message?: string, code?: string);
  static readonly ERR_NETWORK = "ERR_NETWORK";
  static from(error: Error): AxiosError;
  code?: string;
}
export declare class Box<T> { constructor(value: T); value: T; static of<U>(v: U): Box<U>; }
export interface AxiosStatic { AxiosError: typeof AxiosError; Box: typeof Box; }
export declare function register(ctor: typeof AxiosError): void;
export declare const make: new (x: number) => AxiosError;
