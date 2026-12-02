declare module "node:path" {
    namespace path {
        interface ParsedPath { root: string }
        function join(...paths: string[]): string;
        const sep: "/" | "\\";
    }
    namespace path {
        export { path as posix };
    }
    export = path;
}
declare module "path" {
    import path = require("node:path");
    export = path;
}
