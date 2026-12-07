export declare class Page {
    constructor(url: string);
    url(): string;
    title: string;
    static create(): Page;
}

export type P = Partial<Page>;
