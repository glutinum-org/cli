export interface LineDecorationSpec {
    attributes?: { [key: string]: string };
    class?: string;
}
export type Headers = { [name: string]: string | string[] };
export interface Counts { [key: string]: number }
export interface Mixed { [key: string]: number; total: number }
export interface StringMap { [name: string]: string | undefined }
