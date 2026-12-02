export declare namespace stream {
    class Readable {
        close(callback?: (error?: string) => void): void;
        wrap(stream: string): this;
    }
}
export declare class ReadStream extends stream.Readable {
    close(callback?: (error?: number) => void): void;
    bytesRead: number;
}
