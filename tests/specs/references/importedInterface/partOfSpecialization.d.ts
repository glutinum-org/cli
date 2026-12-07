import { Page, PageAssertions, GenericAssertions, Locator } from "./types";

type Matchers<T> = { not: Matchers<T> } & (T extends Page
    ? PageAssertions & GenericAssertions<void>
    : T extends Locator
        ? Locator & GenericAssertions<void>
        : GenericAssertions<void>);

export declare function expect<T>(actual: T): Matchers<T>;
