namespace ChatBotAPI.Models.Responses;

/// <summary>
/// Represents a response from a chat query operation.
/// </summary>
public class ChatResponse
{
    /// <summary>
    /// The answer or response from the AI service.
    /// </summary>
    public string Answer { get; set; }

    /// <summary>
    /// The number of tokens used in the prompt.
    /// </summary>
    public int PromptTokens { get; set; }

    /// <summary>
    /// The number of tokens used in the completion.
    /// </summary>
    public int CompletionTokens { get; set; }

    /// <summary>
    /// The estimated cost of the API call.
    /// </summary>
    public decimal EstimatedCost { get; set; }
}
