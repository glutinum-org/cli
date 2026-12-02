export interface Failure { claim: string; reason: string }
export declare class BaseError extends Error { code: string }
export declare class ClaimFailed extends BaseError implements Failure { claim: string; reason: string }
export declare class DatabaseError extends Error implements Failure { claim: string; reason: string }
