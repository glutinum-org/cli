import * as helpers from './helpers.js';
type HelpersType = typeof helpers;
export interface Api extends HelpersType {
    (selector: string): string;
    root(): string;
}
export declare const api: Api;
