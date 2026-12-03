declare const HTML_RESULT = 1;
declare const SVG_RESULT = 2;
type ResultType = typeof HTML_RESULT | typeof SVG_RESULT;
export type UncompiledTemplateResult<T extends ResultType = ResultType> = {
    ['_$litType$']: T;
    strings: string[];
};
export type TemplateResult<T extends ResultType = ResultType> = UncompiledTemplateResult<T>;
export declare const html: (strings: TemplateStringsArray, ...values: unknown[]) => TemplateResult<1>;
export declare function svg(strings: TemplateStringsArray): TemplateResult<2>;
export declare function any(strings: TemplateStringsArray): TemplateResult;
