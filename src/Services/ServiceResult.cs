namespace ChatBotAPI.Services;

/// <summary>
/// Result object for service operations, providing a consistent way to return success/failure with data.
/// </summary>
public class ServiceResult<T>
{
    /// <summary>
    /// Indicates whether the operation was successful.
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// The result data if successful.
    /// </summary>
    public T Data { get; set; }

    /// <summary>
    /// Error message if the operation failed.
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// HTTP status code for the response.
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// Creates a successful service result.
    /// </summary>
    public static ServiceResult<T> Success(T data, string message = null, int statusCode = 200)
    {
        return new ServiceResult<T>
        {
            IsSuccess = true,
            Data = data,
            ErrorMessage = message,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Creates a failed service result.
    /// </summary>
    public static ServiceResult<T> Failure(string errorMessage, int statusCode = 400)
    {
        return new ServiceResult<T>
        {
            IsSuccess = false,
            Data = default,
            ErrorMessage = errorMessage,
            StatusCode = statusCode
        };
    }
}
