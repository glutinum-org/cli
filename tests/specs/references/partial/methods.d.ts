export interface Page {
    url(): string;
    title: string;
    callback: (value: number) => void;
    readonly id: number;
    already?(): void;
}

export type P = Partial<Page>;

export type ReadonlyPartial = Partial<Readonly<Page>>;
