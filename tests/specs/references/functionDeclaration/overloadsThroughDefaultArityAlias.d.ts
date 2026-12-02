export interface Header { alg: string }
export type GetKey<KeyType extends CryptoKey | Uint8Array = CryptoKey | Uint8Array> = (header: Header) => Promise<KeyType>;
export interface Result<P> { payload: P }
export interface Resolved<K> { key: K }
export declare function verify<P = string, KeyType extends CryptoKey | Uint8Array = CryptoKey | Uint8Array>(jwt: string, getKey: GetKey<KeyType>): Promise<Result<P> & Resolved<KeyType>>;
export declare function verify<P = string>(jwt: string, key: Uint8Array | GetKey): Promise<Result<P> & Partial<Resolved<Uint8Array>>>;
