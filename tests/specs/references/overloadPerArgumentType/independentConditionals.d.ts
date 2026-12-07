export interface Base { id: string; }
export interface Derived extends Base { value: string; }
export interface X { x: string; }
export interface Y { y: string; }

type M<T> = { marker: string } & (T extends Base ? X : {}) & (T extends Derived ? Y : {});

export interface Expect {
  check<T>(actual: T): M<T>;
}
