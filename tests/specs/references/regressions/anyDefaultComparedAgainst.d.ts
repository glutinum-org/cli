type EventMap<T> = Record<keyof T, any[]>;
type IfEventMap<Events extends EventMap<Events>, True, False> = {} extends Events ? False : True;
type EventNames<Events extends EventMap<Events>, EventName extends string | symbol> = IfEventMap<
    Events,
    EventName | (keyof Events & (string | symbol)),
    string | symbol
>;
type Listener<Events extends EventMap<Events>, EventName extends string | symbol> = IfEventMap<
    Events,
    (...args: EventName extends keyof Events ? Events[EventName] : any[]) => void,
    (...args: any[]) => void
>;
export declare class EventEmitter<T extends EventMap<T> = any> {
    on<E extends string | symbol>(eventName: EventNames<T, E>, listener: Listener<T, E>): this;
    emit<E extends string | symbol>(eventName: EventNames<T, E>, ...args: any[]): boolean;
}
