export type P = Partial<{
    url(): string;
    title: string;
}>;

export declare function patch(page: Partial<{ url(): string; title: string }>): void;
