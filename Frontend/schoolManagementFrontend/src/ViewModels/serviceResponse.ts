export interface ServiceResponse<T> {
    isSuccess: boolean;
    message: string;
    statusCode: number;
    data: T | null;
}