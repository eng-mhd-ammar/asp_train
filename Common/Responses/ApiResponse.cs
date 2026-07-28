namespace Common.Responses;

public class ApiResponse<T>
{
    public bool Status { get; set; }

    public string Message { get; set; }

    public T Data { get; set; }

    public object? Pagination { get; set; }

    public ApiResponse(
        bool status,
        string message,
        T data,
        object? pagination = null)
    {
        Status = status;
        Message = message;
        Data = data;
        Pagination = pagination;
    }
}