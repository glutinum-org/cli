export type Decibels = number;
export type Seconds = number;
export type Note = "C4" | "D4";
export declare function volume(value: Decibels | number): void;
export declare function time(value: Seconds | Decibels | string): void;
export declare function note(value: Note | string): void;
export interface Opts { gain: number | Decibels; when?: Seconds | number | null }
export type Gain = Decibels | number | string;
