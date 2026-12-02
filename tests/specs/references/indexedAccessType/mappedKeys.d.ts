export interface DataTypeMap { void: "void"; i8: "number"; u64: "bigint" }

export type DataType = { [K in keyof DataTypeMap]: K }[keyof DataTypeMap];
