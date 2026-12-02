export type StandardSchemaV1 = {
    readonly '~standard': {
        readonly version: 1;
        readonly vendor: string;
    };
};
export type InferVersion<Schema extends StandardSchemaV1> = Schema['~standard'] extends { readonly version: infer V } ? V : unknown;
export declare function parse<Schema extends StandardSchemaV1>(schema: Schema): InferVersion<Schema>;
