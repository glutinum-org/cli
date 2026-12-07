export interface Page {
    url(): string;
    title: string;
}

export type Nested = Partial<Partial<Page>>;

export interface Holder {
    page: Partial<Page>;
    update(page: Partial<Page>): Partial<Page>;
}

export declare function patch(page: Partial<Page>): Partial<Page>;
