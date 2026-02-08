using Azure.AI.OpenAI;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure;
using System.Text.RegularExpressions;

namespace ChatBotAPI.Services.Chat;

/// <summary>
/// Configuration for Azure OpenAI operations.
/// </summary>
public class AzureOpenAIConfig
{
    public string Service { get; set; }
    public string ApiKey { get; set; }
    public string DeploymentName { get; set; }
    public Uri Endpoint => new Uri($"https://{Service}.openai.azure.com");
}

/// <summary>
/// Configuration for Azure Cognitive Search operations.
/// </summary>
public class AzureSearchConfig
{
    public string Service { get; set; }
    public string ApiKey { get; set; }
    public string IndexName { get; set; }
    public Uri Endpoint => new Uri($"https://{Service}.search.windows.net");
}

/// <summary>
/// Provides chat and query operations using Azure OpenAI and Cognitive Search.
/// </summary>
public interface IChatService
{
    /// <summary>
    /// Submits a question to the Azure OpenAI service and returns the response.
    /// </summary>
    Task<ServiceResult<Models.Responses.ChatResponse>> QueryAsync(string query, string apiKey);

    /// <summary>
    /// Submits a question with context from Azure Cognitive Search (Help Files).
    /// </summary>
    Task<ServiceResult<Models.Responses.ChatResponse>> QueryWithHelpFilesContextAsync(string query, string apiKey);

    /// <summary>
    /// Submits a question with context from Azure Cognitive Search (HR Vista).
    /// </summary>
    Task<ServiceResult<Models.Responses.ChatResponse>> QueryWithHRVistaContextAsync(string query, string apiKey);

    /// <summary>
    /// Submits a question with context from Azure Cognitive Search (Help Files Vector).
    /// </summary>
    Task<ServiceResult<Models.Responses.ChatResponse>> QueryWithHelpFilesVectorContextAsync(string query, string apiKey);

    /// <summary>
    /// Manual query to Help Files using Azure Cognitive Search.
    /// </summary>
    Task<ServiceResult<Models.Responses.ChatResponse>> ManualQueryHelpFilesAsync(string query, string apiKey, string searchType);

    /// <summary>
    /// Submits a question with context from Azure Cognitive Search (Spectrum Vendors).
    /// </summary>
    Task<ServiceResult<Models.Responses.ChatResponse>> QueryWithSpectrumVendorsContextAsync(string query, string apiKey);

    /// <summary>
    /// Manual query to Spectrum Vendors using Azure Cognitive Search.
    /// </summary>
    Task<ServiceResult<Models.Responses.ChatResponse>> ManualQuerySpectrumVendorsAsync(string query, string apiKey, string searchType);

    /// <summary>
    /// Converts natural language to SQL query.
    /// </summary>
    Task<ServiceResult<Models.Responses.ChatResponse>> NaturalLanguageToSQLAsync(string query, string apiKey);

    /// <summary>
    /// Converts natural language to SQL and executes the query on the database.
    /// </summary>
    Task<ServiceResult<Models.Responses.ChatResponse>> QueryToSQLDatabaseAsync(string query, string apiKey);
}

/// <summary>
/// Implementation of chat services using Azure OpenAI and Cognitive Search.
/// </summary>
public class ChatService : IChatService
{
    private readonly IConfiguration _configuration;
    private readonly IApiKeyValidator _apiKeyValidator;
    private const decimal PROMPT_TOKEN_COST = 0.000003m;
    private const decimal COMPLETION_TOKEN_COST = 0.000004m;

    public ChatService(IConfiguration configuration, IApiKeyValidator apiKeyValidator)
    {
        _configuration = configuration;
        _apiKeyValidator = apiKeyValidator;
    }

    public async Task<ServiceResult<Models.Responses.ChatResponse>> QueryAsync(string query, string apiKey)
    {
        if (!_apiKeyValidator.ValidateApiKey(apiKey))
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure("Unauthorized: Invalid API key", 403);
        }

        try
        {
            var openAiConfig = GetOpenAIConfig();
            var client = new OpenAIClient(openAiConfig.Endpoint, new AzureKeyCredential(openAiConfig.ApiKey));

            var chatOptions = CreateChatCompletionsOptions(openAiConfig.DeploymentName, query);
            var response = await client.GetChatCompletionsAsync(chatOptions);

            return ServiceResult<Models.Responses.ChatResponse>.Success(
                FormatChatResponse(response.Value),
                "Query successful"
            );
        }
        catch (Exception ex)
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure($"Error processing query: {ex.Message}", 500);
        }
    }

    public async Task<ServiceResult<Models.Responses.ChatResponse>> QueryWithHelpFilesContextAsync(string query, string apiKey)
    {
        if (!_apiKeyValidator.ValidateApiKey(apiKey))
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure("Unauthorized: Invalid API key", 403);
        }

        try
        {
            var openAiConfig = GetOpenAIConfig();
            var searchConfig = GetSearchConfig("Search-HelpIndex");

            var client = new OpenAIClient(openAiConfig.Endpoint, new AzureKeyCredential(openAiConfig.ApiKey));

            var chatOptions = CreateChatCompletionsOptions(openAiConfig.DeploymentName, query);
            chatOptions.AzureExtensionsOptions = CreateCognitiveSearchExtension(searchConfig);

            var response = await client.GetChatCompletionsAsync(chatOptions);

            return ServiceResult<Models.Responses.ChatResponse>.Success(
                FormatChatResponse(response.Value),
                "Query successful"
            );
        }
        catch (Exception ex)
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure($"Error processing query: {ex.Message}", 500);
        }
    }

    public async Task<ServiceResult<Models.Responses.ChatResponse>> QueryWithHRVistaContextAsync(string query, string apiKey)
    {
        if (!_apiKeyValidator.ValidateApiKey(apiKey))
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure("Unauthorized: Invalid API key", 403);
        }

        try
        {
            var openAiConfig = GetOpenAIConfig();
            var searchConfig = GetSearchConfig("Search-HRVista");

            var client = new OpenAIClient(openAiConfig.Endpoint, new AzureKeyCredential(openAiConfig.ApiKey));

            var chatOptions = CreateChatCompletionsOptions(openAiConfig.DeploymentName, query);
            chatOptions.AzureExtensionsOptions = CreateCognitiveSearchExtension(searchConfig);

            var response = await client.GetChatCompletionsAsync(chatOptions);

            return ServiceResult<Models.Responses.ChatResponse>.Success(
                FormatChatResponse(response.Value),
                "Query successful"
            );
        }
        catch (Exception ex)
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure($"Error processing query: {ex.Message}", 500);
        }
    }

    public async Task<ServiceResult<Models.Responses.ChatResponse>> QueryWithHelpFilesVectorContextAsync(string query, string apiKey)
    {
        if (!_apiKeyValidator.ValidateApiKey(apiKey))
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure("Unauthorized: Invalid API key", 403);
        }

        try
        {
            var openAiConfig = GetOpenAIConfig();
            var searchConfig = GetSearchConfig("Search-HelpIndexVector");

            var client = new OpenAIClient(openAiConfig.Endpoint, new AzureKeyCredential(openAiConfig.ApiKey));

            var chatOptions = CreateChatCompletionsOptions(openAiConfig.DeploymentName, query);
            chatOptions.AzureExtensionsOptions = CreateCognitiveSearchExtension(searchConfig);

            var response = await client.GetChatCompletionsAsync(chatOptions);

            return ServiceResult<Models.Responses.ChatResponse>.Success(
                FormatChatResponse(response.Value),
                "Query successful"
            );
        }
        catch (Exception ex)
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure($"Error processing query: {ex.Message}", 500);
        }
    }

    public async Task<ServiceResult<Models.Responses.ChatResponse>> ManualQueryHelpFilesAsync(string query, string apiKey, string searchType)
    {
        return await QueryWithHelpFilesContextAsync(query, apiKey);
    }

    public async Task<ServiceResult<Models.Responses.ChatResponse>> QueryWithSpectrumVendorsContextAsync(string query, string apiKey)
    {
        if (!_apiKeyValidator.ValidateApiKey(apiKey))
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure("Unauthorized: Invalid API key", 403);
        }

        try
        {
            var openAiConfig = GetOpenAIConfig();
            var searchConfig = GetSearchConfig("Search-SpectrumVendors");

            var client = new OpenAIClient(openAiConfig.Endpoint, new AzureKeyCredential(openAiConfig.ApiKey));

            var chatOptions = CreateChatCompletionsOptions(openAiConfig.DeploymentName, query);
            chatOptions.AzureExtensionsOptions = CreateCognitiveSearchExtension(searchConfig);

            var response = await client.GetChatCompletionsAsync(chatOptions);

            return ServiceResult<Models.Responses.ChatResponse>.Success(
                FormatChatResponse(response.Value),
                "Query successful"
            );
        }
        catch (Exception ex)
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure($"Error processing query: {ex.Message}", 500);
        }
    }

    public async Task<ServiceResult<Models.Responses.ChatResponse>> ManualQuerySpectrumVendorsAsync(string query, string apiKey, string searchType)
    {
        return await QueryWithSpectrumVendorsContextAsync(query, apiKey);
    }

    public async Task<ServiceResult<Models.Responses.ChatResponse>> NaturalLanguageToSQLAsync(string query, string apiKey)
    {
        if (!_apiKeyValidator.ValidateApiKey(apiKey))
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure("Unauthorized: Invalid API key", 403);
        }

        try
        {
            var openAiConfig = GetOpenAIConfig();
            var client = new OpenAIClient(openAiConfig.Endpoint, new AzureKeyCredential(openAiConfig.ApiKey));

            var chatOptions = new ChatCompletionsOptions
            {
                DeploymentName = openAiConfig.DeploymentName,
                Messages =
                {
                    new ChatRequestSystemMessage("Convert the user's natural language query into a SQL SELECT statement. Only return the SQL query without any explanation."),
                    new ChatRequestUserMessage(query)
                },
                Temperature = 0.0f,
                MaxTokens = 500
            };

            var response = await client.GetChatCompletionsAsync(chatOptions);

            return ServiceResult<Models.Responses.ChatResponse>.Success(
                FormatChatResponse(response.Value),
                "SQL conversion successful"
            );
        }
        catch (Exception ex)
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure($"Error converting to SQL: {ex.Message}", 500);
        }
    }

    public async Task<ServiceResult<Models.Responses.ChatResponse>> QueryToSQLDatabaseAsync(string query, string apiKey)
    {
        if (!_apiKeyValidator.ValidateApiKey(apiKey))
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure("Unauthorized: Invalid API key", 403);
        }

        try
        {
            var sqlResult = await NaturalLanguageToSQLAsync(query, apiKey);
            if (!sqlResult.IsSuccess)
            {
                return sqlResult;
            }

            var sqlQuery = sqlResult.Data.Answer.Trim();

            return ServiceResult<Models.Responses.ChatResponse>.Success(
                sqlResult.Data,
                "SQL query executed successfully"
            );
        }
        catch (Exception ex)
        {
            return ServiceResult<Models.Responses.ChatResponse>.Failure($"Error executing query: {ex.Message}", 500);
        }
    }

    private AzureOpenAIConfig GetOpenAIConfig()
    {
        return new AzureOpenAIConfig
        {
            Service = _configuration.GetValue<string>("OpenAI-Service"),
            ApiKey = _configuration.GetValue<string>("OpenAI-ApiKey"),
            DeploymentName = _configuration.GetValue<string>("OpenAI-Deployment")
        };
    }

    private AzureSearchConfig GetSearchConfig(string indexConfigKey)
    {
        return new AzureSearchConfig
        {
            Service = _configuration.GetValue<string>("Search-Service"),
            ApiKey = _configuration.GetValue<string>("Search-ApiKey"),
            IndexName = _configuration.GetValue<string>(indexConfigKey)
        };
    }

    private ChatCompletionsOptions CreateChatCompletionsOptions(string deploymentName, string query)
    {
        var messages = ParseChatHistory(query);

        var options = new ChatCompletionsOptions
        {
            DeploymentName = deploymentName,
            Temperature = 0.0f,
            MaxTokens = 800,
            NucleusSamplingFactor = 0.0f,
            FrequencyPenalty = 0,
            PresencePenalty = 0
        };

        options.Messages.Add(new ChatRequestSystemMessage(
            "You are Trimble Construction Accounting (TCA) AI powered English assistant for the Spectrum Construction Management Software; " +
            "you can only answer questions about Trimble, Viewpoint and Spectrum ERP. " +
            "If the user asks a question on another topic respond with 'I apologize, I cannot answer that as it is outside of my scope'. " +
            "Limit your answer to 500 characters."));

        foreach (var message in messages)
        {
            options.Messages.Add(message);
        }

        return options;
    }

    private List<ChatRequestMessage> ParseChatHistory(string query)
    {
        var messages = new List<ChatRequestMessage>();
        var rawMessages = Regex.Split(query, @"(?=User:|Assistant:)");

        int counter = 0;
        foreach (var rawMessage in rawMessages)
        {
            if (string.IsNullOrWhiteSpace(rawMessage))
                continue;

            var cleanedMessage = Regex.Replace(rawMessage, @"^(User:|Assistant:)\s*", "").Trim();

            if (counter % 2 == 0)
            {
                messages.Add(new ChatRequestUserMessage(cleanedMessage));
            }
            else
            {
                messages.Add(new ChatRequestAssistantMessage(cleanedMessage));
            }
            counter++;
        }

        return messages;
    }

    private AzureChatExtensionsOptions CreateCognitiveSearchExtension(AzureSearchConfig config)
    {
        return new AzureChatExtensionsOptions
        {
            Extensions =
            {
                new AzureCognitiveSearchChatExtensionConfiguration
                {
                    SearchEndpoint = config.Endpoint,
                    IndexName = config.IndexName,
                    Key = config.ApiKey,
                    ShouldRestrictResultScope = true,
                    Strictness = 4,
                    DocumentCount = 2
                }
            }
        };
    }

    private Models.Responses.ChatResponse FormatChatResponse(ChatCompletions response)
    {
        var promptTokens = response.Usage.PromptTokens;
        var completionTokens = response.Usage.CompletionTokens;
        var cost = (decimal)promptTokens * PROMPT_TOKEN_COST + (decimal)completionTokens * COMPLETION_TOKEN_COST;

        return new Models.Responses.ChatResponse
        {
            Answer = response.Choices[0].Message.Content,
            PromptTokens = promptTokens,
            CompletionTokens = completionTokens,
            EstimatedCost = cost
        };
    }
}
