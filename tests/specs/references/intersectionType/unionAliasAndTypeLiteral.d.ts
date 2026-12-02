export type Extension = { extension: Extension } | readonly Extension[];
export interface StateField<T> { value: T }
export declare function hoverTooltip(source: string): Extension & { active: StateField<string[]> };
