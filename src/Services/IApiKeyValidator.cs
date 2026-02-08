namespace ChatBotAPI.Services;

/// <summary>
/// Validates API keys for authorization.
/// </summary>
public interface IApiKeyValidator
{
    /// <summary>
    /// Validates the provided API key against the configuration.
    /// </summary>
    bool ValidateApiKey(string providedKey);
}

/// <summary>
/// Implementation of API key validation.
/// </summary>
public class ApiKeyValidator : IApiKeyValidator
{
    private readonly IConfiguration _configuration;

    public ApiKeyValidator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public bool ValidateApiKey(string providedKey)
    {
        if (string.IsNullOrEmpty(providedKey))
            return false;

        var configuredKey = _configuration.GetValue<string>("ApiKey");
        return configuredKey == providedKey;
    }
}
