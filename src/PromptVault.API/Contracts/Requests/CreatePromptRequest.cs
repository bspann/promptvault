namespace PromptVault.API.Contracts.Requests;

/// <summary>
/// Request body for creating a new prompt.
/// </summary>
public record CreatePromptRequest(
    string Title,
    string Content,
    string ModelType,
    List<string>? Tags = null
);
