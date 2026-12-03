export interface Child { name: string }
export interface Helper<C> { children: C[] }
declare global {
    namespace Mixins {
        interface Box<C extends Child = Child> extends Helper<C> {}
    }
}
