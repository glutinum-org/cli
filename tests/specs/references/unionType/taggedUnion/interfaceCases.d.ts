export interface ShapeBase { id: string }
export interface Circle extends ShapeBase { kind: "circle"; radius: number }
export interface Square extends ShapeBase { kind: "square"; size: number }
export type Shape = Circle | Square;
