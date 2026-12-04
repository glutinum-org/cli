export enum SyntaxKind {
    EqualsToken = 64,
    PlusEqualsToken = 65
}

export type CompoundAssignmentOperator = SyntaxKind.PlusEqualsToken;

export type AssignmentOperator = SyntaxKind.EqualsToken | CompoundAssignmentOperator | string;

export declare function operatorText(operator: AssignmentOperator): string;
