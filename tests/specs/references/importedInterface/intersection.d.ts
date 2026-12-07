import { Overloaded, Other, Locator, TimeoutError, Callback, Options, PageAssertions } from "./types";

export type WithLiteral = Overloaded & { extra: string };
export type TwoInterfaces = Overloaded & Other;
export type ClassAndInterface = Locator & Other;
export type ErrorAndInterface = TimeoutError & Other;
export type CallbackAndInterface = Callback & Overloaded;
export type AliasAndInterface = Options & Overloaded;
export type Flattened = PageAssertions & { extra: string };

export interface Holder {
    inline: Overloaded & { extra: string };
}
