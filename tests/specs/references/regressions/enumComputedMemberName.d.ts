export declare enum Events { ATTACHING = "hlsMediaAttaching" }
export interface Listeners {
    [Events.ATTACHING]: (data: string) => void;
}
