export interface Modes { fast: "f"; slow: "s" }

export type Mode = Modes[keyof Modes];
