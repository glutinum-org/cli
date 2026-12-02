export declare class Howl {
    constructor(src: string);
    play(): number;
}
export interface HowlerGlobal {
    volume(): number;
}
declare const Howler: HowlerGlobal;
import { Howl as _Howl, HowlerGlobal as _HowlerGlobal } from ".";
export { Howler };
declare global {
    interface Howl extends _Howl {}
    interface HowlerGlobal extends _HowlerGlobal {}
    var Howler: HowlerGlobal;
}
