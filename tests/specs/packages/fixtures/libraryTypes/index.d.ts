export interface Node<T> { context: T }
export type Connections<T> = Readonly<{
    outputs: Set<Node<T>>;
    byName: Map<string, Node<T>>;
    weak: WeakMap<object, number>;
    buffer: ArrayBuffer;
    view: DataView;
    readonlyMap: ReadonlyMap<string, number>;
    pending: PromiseLike<number>;
    key: PropertyKey;
}>;
