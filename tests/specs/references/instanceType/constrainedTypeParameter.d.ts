export declare class Request { url: string }
export declare function createServer<R extends typeof Request = typeof Request>(
    onRequest: (request: InstanceType<R>) => void
): void;
