export interface Circle { kind: "circle"; radius: number; area(): number }
export interface Square { kind: "square"; size: number }
export type Shape = Circle | Square;
