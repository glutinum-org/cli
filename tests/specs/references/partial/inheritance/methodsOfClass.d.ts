export declare class Page {
    url(): string;
    title: string;
}

export interface Draft extends Partial<Page> {
    id: number;
}
