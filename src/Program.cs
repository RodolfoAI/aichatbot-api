using Microsoft.EntityFrameworkCore;
using ChatBotAPI.Services;
using ChatBotAPI.Services.Authentication;
using ChatBotAPI.Services.Chat;
using ChatBotAPI.Models.Responses;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DataContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Register custom services
builder.Services.AddScoped<IApiKeyValidator, ApiKeyValidator>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IChatService, ChatService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();
app.UseCors("AllowAll");

/// <summary>
/// Submits a question to Azure OpenAI and returns the response.
/// </summary>
app.MapPost("/Chat/Question", async (IChatService chatService, ChatRequest model) =>
{
    var result = await chatService.QueryAsync(model.Query, model.Key);
    var response = ApiResponse<ChatResponse>.Ok(result.Data, result.ErrorMessage);
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostQuestion")
.WithOpenApi()
.WithDescription("Query Azure OpenAI service with a question");

/// <summary>
/// Submits a question with context from Help Files (Azure Cognitive Search).
/// </summary>
app.MapPost("/Chat/Question/HelpFiles", async (IChatService chatService, ChatRequest model) =>
{
    var result = await chatService.QueryWithHelpFilesContextAsync(model.Query, model.Key);
    var response = ApiResponse<ChatResponse>.Ok(result.Data, result.ErrorMessage);
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostQuestionHelpFiles")
.WithOpenApi()
.WithDescription("Query with Help Files context from Azure Cognitive Search");

/// <summary>
/// Submits a question with context from HR Vista (Azure Cognitive Search).
/// </summary>
app.MapPost("/Chat/Question/HRVista", async (IChatService chatService, ChatRequest model) =>
{
    var result = await chatService.QueryWithHRVistaContextAsync(model.Query, model.Key);
    var response = ApiResponse<ChatResponse>.Ok(result.Data, result.ErrorMessage);
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostQuestionHRVista")
.WithOpenApi()
.WithDescription("Query with HR Vista context from Azure Cognitive Search");

/// <summary>
/// Submits a question with context from Help Files Vector (Azure Cognitive Search).
/// </summary>
app.MapPost("/Chat/Question/HelpFilesVector", async (IChatService chatService, ChatRequest model) =>
{
    var result = await chatService.QueryWithHelpFilesVectorContextAsync(model.Query, model.Key);
    var response = ApiResponse<ChatResponse>.Ok(result.Data, result.ErrorMessage);
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostQuestionHelpFilesVector")
.WithOpenApi()
.WithDescription("Query with Help Files Vector context from Azure Cognitive Search");

/// <summary>
/// Manual query to Help Files using Azure Cognitive Search.
/// </summary>
app.MapPost("/Chat/Manual/HelpFiles", async (IChatService chatService, ChatRequest model) =>
{
    var result = await chatService.ManualQueryHelpFilesAsync(model.Query, model.Key, model.Type);
    var response = ApiResponse<ChatResponse>.Ok(result.Data, result.ErrorMessage);
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostManualHelpFiles")
.WithOpenApi()
.WithDescription("Manual query to Help Files");

/// <summary>
/// Submits a question with context from Spectrum Vendors (Azure Cognitive Search).
/// </summary>
app.MapPost("/Chat/Question/SpectrumVendors", async (IChatService chatService, ChatRequest model) =>
{
    var result = await chatService.QueryWithSpectrumVendorsContextAsync(model.Query, model.Key);
    var response = ApiResponse<ChatResponse>.Ok(result.Data, result.ErrorMessage);
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostQuestionSpectrumVendors")
.WithOpenApi()
.WithDescription("Query with Spectrum Vendors context from Azure Cognitive Search");

/// <summary>
/// Manual query to Spectrum Vendors using Azure Cognitive Search.
/// </summary>
app.MapPost("/Chat/Manual/SpectrumVendors", async (IChatService chatService, ChatRequest model) =>
{
    var result = await chatService.ManualQuerySpectrumVendorsAsync(model.Query, model.Key, model.Type);
    var response = ApiResponse<ChatResponse>.Ok(result.Data, result.ErrorMessage);
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostManualSpectrumVendors")
.WithOpenApi()
.WithDescription("Manual query to Spectrum Vendors");

/// <summary>
/// Converts natural language to SQL query.
/// </summary>
app.MapPost("/Chat/nlp2sql/SpectrumVendors", async (IChatService chatService, ChatRequest model) =>
{
    var result = await chatService.NaturalLanguageToSQLAsync(model.Query, model.Key);
    var response = ApiResponse<ChatResponse>.Ok(result.Data, result.ErrorMessage);
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostNLP2SQL")
.WithOpenApi()
.WithDescription("Convert natural language to SQL");

/// <summary>
/// Converts natural language to SQL and executes the query.
/// </summary>
app.MapPost("/Chat/Query/SpectrumVendors", async (IChatService chatService, ChatRequest model) =>
{
    var result = await chatService.QueryToSQLDatabaseAsync(model.Query, model.Key);
    var response = ApiResponse<ChatResponse>.Ok(result.Data, result.ErrorMessage);
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostQuerySQL")
.WithOpenApi()
.WithDescription("Convert natural language to SQL and execute on database");

/// <summary>
/// Creates a new user account.
/// </summary>
app.MapPost("/Chat/CreateUser", async (IAuthenticationService authService, CreateUserRequest request) =>
{
    var result = await authService.CreateUserAsync(request.Username, request.Email, request.Password, request.ApiKey);
    
    var response = result.IsSuccess
        ? ApiResponse<object>.Ok(null, result.ErrorMessage)
        : ApiResponse<object>.Fail(result.ErrorMessage);
    
    return Results.Json(response, statusCode: result.StatusCode);
})
.WithName("PostCreateUser")
.WithOpenApi()
.WithDescription("Create a new user account");

/// <summary>
/// Authenticates a user with credentials.
/// </summary>
app.MapPost("/Chat/Login", async (IAuthenticationService authService, LoginRequest request) =>
{
    var result = await authService.LoginAsync(request.Email, request.Password, request.ApiKey);
    
    if (result.IsSuccess)
    {
        var userDto = new UserDto
        {
            Email = result.Data.Email,
            Username = result.Data.Username
        };
        var authResponse = new AuthResponse
        {
            IsAuthenticated = true,
            Message = "Login successful",
            User = userDto
        };
        var response = ApiResponse<AuthResponse>.Ok(authResponse, "Login successful");
        return Results.Json(response, statusCode: 200);
    }
    else
    {
        var response = ApiResponse<AuthResponse>.Fail(result.ErrorMessage);
        return Results.Json(response, statusCode: result.StatusCode);
    }
})
.WithName("PostLogin")
.WithOpenApi()
.WithDescription("Authenticate user with email and password");

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .WithName("GetHealth")
    .WithOpenApi()
    .WithDescription("Check if the service is healthy");

app.Run();