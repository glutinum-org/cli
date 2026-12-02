export interface Point {
    x: number;
    matrixTransform(matrix: string): Point;
}

export declare var Point: {
    prototype: Point;
    new (x?: number): Point;
};

export interface Size {
    readonly width: number;
    scale(factor: number): Size;
}
