export type Decibels = number;
export type Note = "C4" | "D4";
export interface UnitMap {
    number: number;
    decibels: Decibels;
    frequency: Note | number;
}
export type Unit = UnitMap[keyof UnitMap];
