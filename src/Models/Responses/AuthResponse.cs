namespace ChatBotAPI.Models.Responses;

/// <summary>
/// Response for user authentication operations.
/// </summary>
public class AuthResponse
{
    /// <summary>
    /// Indicates whether authentication was successful.
    /// </summary>
    public bool IsAuthenticated { get; set; }

    /// <summary>
    /// Message describing the authentication result.
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// The authenticated user's information.
    /// </summary>
    public UserDto User { get; set; }
}

/// <summary>
/// Data transfer object for user information.
/// </summary>
public class UserDto
{
    /// <summary>
    /// The user's email address.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// The user's username.
    /// </summary>
    public string Username { get; set; }
}
