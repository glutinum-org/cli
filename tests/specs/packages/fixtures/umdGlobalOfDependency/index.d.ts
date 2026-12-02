export interface Paint { fill: ['within', Geo.Geo] | ['zoom']; line: string }
export interface Ops { setPaint: [string, Paint[keyof Paint]]; data: Geo.Geo | string }
