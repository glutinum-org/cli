import { Matchers } from "./matchers";

declare function expectDefault<T>(actual: T): Matchers<T>;
export default expectDefault;
