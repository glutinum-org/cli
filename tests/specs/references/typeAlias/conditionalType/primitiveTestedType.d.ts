type Box<T> = T extends string ? { text: T } : { value: T };

export interface Boxes {
  box<T>(value: T): Box<T>;
  wrap<T>(value: T): { value: T };
}
