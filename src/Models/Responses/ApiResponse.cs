namespace ChatBotAPI.Models.Responses;

/// <summary>
/// Generic API response wrapper for consistent response formatting.
/// </summary>
public class ApiResponse<T>
{
    /// <summary>
    /// Indicates whether the request was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Human-readable message describing the operation result.
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// The response data payload.
    /// </summary>
    public T Data { get; set; }

    /// <summary>
    /// Error details if the request failed.
    /// </summary>
    public ErrorDetails Error { get; set; }

    /// <summary>
    /// Creates a successful API response.
    /// </summary>
    public static ApiResponse<T> Ok(T data, string message = "Request successful")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            Error = null
        };
    }

    /// <summary>
    /// Creates a failed API response.
    /// </summary>
    public static ApiResponse<T> Fail(string message, ErrorDetails error = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Data = default,
            Error = error ?? new ErrorDetails { Code = "UNKNOWN_ERROR", Description = message }
        };
    }
}

/// <summary>
/// Contains error details for API responses.
/// </summary>
public class ErrorDetails
{
    /// <summary>
    /// Error code for client-side handling.
    /// </summary>
    public string Code { get; set; }

    /// <summary>
    /// Human-readable description of the error.
    /// </summary>
    public string Description { get; set; }
}
