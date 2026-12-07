type EventName = "click" | "drop";

export type Handlers = {
    [key in EventName]: (event: string) => void | boolean;
} & {
    name: string;
};
