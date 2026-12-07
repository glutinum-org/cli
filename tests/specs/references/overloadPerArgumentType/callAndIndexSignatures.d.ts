export interface Page { url(): string; }

type Callable<T> =
  T extends Page
    ? ((x: number) => void) & { a: string }
    : { [key: string]: T } & { b: string };

export interface Boxes {
  call<T>(value: T): Callable<T>;
}
