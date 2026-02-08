namespace ChatBotAPI.Services.Authentication;

/// <summary>
/// Provides authentication and user management services.
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    /// Creates a new user account.
    /// </summary>
    Task<ServiceResult<string>> CreateUserAsync(string username, string email, string password, string apiKey);

    /// <summary>
    /// Authenticates a user with email and password.
    /// </summary>
    Task<ServiceResult<User>> LoginAsync(string email, string password, string apiKey);

    /// <summary>
    /// Validates the API key.
    /// </summary>
    bool ValidateApiKey(string providedKey);
}

/// <summary>
/// Implementation of authentication services.
/// </summary>
public class AuthenticationService : IAuthenticationService
{
    private readonly DataContext _context;
    private readonly IConfiguration _configuration;

    public AuthenticationService(DataContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<ServiceResult<string>> CreateUserAsync(string username, string email, string password, string apiKey)
    {
        if (!ValidateApiKey(apiKey))
        {
            return ServiceResult<string>.Failure("Unauthorized: Invalid API key", 403);
        }

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return ServiceResult<string>.Failure("Username, email, and password are required", 400);
        }

        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (existingUser != null)
        {
            return ServiceResult<string>.Failure("Email already registered", 409);
        }

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = HashPassword(password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return ServiceResult<string>.Success("User created successfully", null, 201);
    }

    public async Task<ServiceResult<User>> LoginAsync(string email, string password, string apiKey)
    {
        if (!ValidateApiKey(apiKey))
        {
            return ServiceResult<User>.Failure("Unauthorized: Invalid API key", 403);
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return ServiceResult<User>.Failure("Email and password are required", 400);
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || !VerifyPassword(password, user.PasswordHash))
        {
            return ServiceResult<User>.Failure("Invalid email or password", 401);
        }

        return ServiceResult<User>.Success(user, "Login successful");
    }

    public bool ValidateApiKey(string providedKey)
    {
        var configuredKey = _configuration.GetValue<string>("ApiKey");
        return !string.IsNullOrEmpty(providedKey) && configuredKey == providedKey;
    }

    /// <summary>
    /// Hash password using a secure algorithm (basic implementation).
    /// Note: In production, use BCrypt or PBKDF2.
    /// </summary>
    private static string HashPassword(string password)
    {
        using (var sha256 = System.Security.Cryptography.SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    /// <summary>
    /// Verify password against hash.
    /// </summary>
    private static bool VerifyPassword(string password, string hash)
    {
        var hashOfInput = HashPassword(password);
        return hashOfInput == hash;
    }
}
