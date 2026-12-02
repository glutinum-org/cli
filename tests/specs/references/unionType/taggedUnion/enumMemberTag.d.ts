export declare enum SyntaxKind { ArrayBindingPattern = 206, ComputedPropertyName = 166 }
export interface ArrayBindingPattern { kind: SyntaxKind.ArrayBindingPattern; array: string }
export interface ComputedPropertyName { kind: SyntaxKind.ComputedPropertyName; computed: string }
export type DeclarationName = ArrayBindingPattern | ComputedPropertyName;
