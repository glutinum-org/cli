export interface MxRecord {
    exchange: string;
}

export interface SoaRecord {
    serial: number;
}

export declare function resolve(hostname: string, rrtype: "MX"): Promise<MxRecord[]>;
export declare function resolve(hostname: string, rrtype: "SOA"): Promise<SoaRecord>;
export declare function resolve(hostname: string, rrtype: string): Promise<MxRecord[] | SoaRecord>;

export interface Editor {
    getSelection(focus: true): MxRecord;
    getSelection(focus?: boolean): MxRecord | null;
}
