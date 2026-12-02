declare function escapeHtml(str: string): string;
declare const version: string;
declare class Token {
    content: string;
}
declare namespace utils_d_exports {
    export { escapeHtml };
}
declare class MarkdownIt {
    utils: typeof utils_d_exports;
    render(src: string): string;
    parse(src: string): Token[];
}
declare class Session {
    id: string;
}
declare const current: Session;
export { MarkdownIt as default, current as Session };
