export interface View { dom: string }
export interface Tooltip {
    pos: number;
    create(view: View): View;
    above?: boolean;
    mount?(view: View, pos: number): void;
}
export interface StreamParser<State> {
    name?: string;
    token(stream: string, state: State): string | null;
    startState?(indentUnit: number): State;
}
export interface Chain {
    size: number;
    add(value: string): this;
}
