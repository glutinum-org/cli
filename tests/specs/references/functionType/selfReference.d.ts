export type Fn = (x: Fn) => Fn;

export type Thunk = () => Thunk;

export type Reducer = (state: number, next: Reducer) => Reducer;
