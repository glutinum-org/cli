export declare namespace A { interface Page { a: string } interface PageAssertions { toA(): void } }
export declare namespace B { interface Page { b: string } interface PageAssertions { toB(): void } }
export interface Generic { toBe(): void }
type M<T> = { not: M<T>; } & (T extends A.Page ? A.PageAssertions : T extends B.Page ? B.PageAssertions : Generic);
export declare function expect<T>(actual: T): M<T>;
