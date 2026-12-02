export declare class Range<T> { from: number; value: T }
export declare abstract class RangeValue {
    eq(other: RangeValue): boolean;
    range(from: number, to?: number): Range<this>;
    copy(): this;
}
export declare abstract class Decoration extends RangeValue {
    spec: any;
}
export declare class WidgetDecoration extends Decoration {
    widget: string;
}
