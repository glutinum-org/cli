export { format as formatDate };
export type { FormatOptions as FormatDateOptions };
export interface FormatOptions {
    locale?: string;
}
export declare function format(date: string, options?: FormatOptions): string;
