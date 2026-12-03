export interface EventsMap { [event: string]: any }
export type EventNames<Map extends EventsMap> = keyof Map & (string | symbol);
export type EventParams<Map extends EventsMap, Ev extends EventNames<Map>> = Parameters<Map[Ev]>;
export interface Emitter<M extends EventsMap> {
    emit<Ev extends EventNames<M>>(ev: Ev, ...args: EventParams<M, Ev>): this;
    log(...items: readonly string[]): void;
}
