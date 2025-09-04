namespace ActorTaskMoria.Api.Models;

public class ApiResponse<T>
{
    public List<ApiError> Errors { get; set; } = new();
    public int StatusCode { get; set; }
    public string TraceId { get; set; } = Guid.NewGuid().ToString();
    public bool IsSuccess { get; set; }
    public T? Actor { get; set; }
}

public class ApiResponse : ApiResponse<object> { }
public class ApiError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? AdditionalInfo { get; set; } = string.Empty;
}


