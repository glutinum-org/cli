import * as helpers from './helpers.js';
type HelpersType = typeof helpers;
export interface Api extends HelpersType {
    root(): string;
}
export { contains } from './helpers.js';
export declare const api: Api;
