export interface DotOptions { color: boolean; }
export interface HtmlOptions { open: string; }

export type ReporterDescription = Readonly<
  ['dot'] | ['dot', DotOptions] |
  ['html'] | ['html', HtmlOptions] |
  [string] | [string, any]
>;

export interface Config {
  reporter: ReporterDescription[];
}
