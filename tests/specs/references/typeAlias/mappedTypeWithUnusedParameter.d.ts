export interface EventMap { click: MouseEvent; keydown: KeyboardEvent }
export declare class View { x: number }
export type Handlers<This> = {
    [event in keyof EventMap]?: (this: This, event: EventMap[event], view: View) => boolean | void;
};
export declare function handlers(handlers: Handlers<any>): void;
export declare function observers(observers: Handlers<any>): void;
export interface PluginSpec<V> { eventHandlers?: Handlers<V> }
