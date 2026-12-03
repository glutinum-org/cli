export interface Federated { interactive: boolean }
declare global {
    namespace Mixins {
        interface Box extends Federated {}
    }
}
export {};
