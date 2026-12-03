export interface Action<T extends string = string> { type: T }
export interface UnknownAction extends Action { [extraProps: string]: unknown }
export interface Dispatch<A extends Action = UnknownAction> {
    <T extends A>(action: T, ...extraArgs: any[]): T;
}
export declare function bind(dispatch: Dispatch): void;
export interface Api<D extends Dispatch = Dispatch> { dispatch: D }
