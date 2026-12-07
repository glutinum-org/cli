type Seconds = number;

interface Scheduler<ValueType> {
    callback: (time: Seconds, value?: ValueType) => void;
}

export type NumberScheduler = Scheduler<number> & {
    name: string;
};
