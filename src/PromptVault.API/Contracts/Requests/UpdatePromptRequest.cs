namespace PromptVault.API.Contracts.Requests;

/// <summary>
/// Request body for updating a prompt.
/// All fields are optional - only provided fields are updated.
/// </summary>
public record UpdatePromptRequest(
    string? Title = null,
    string? Content = null,
    List<string>? Tags = null
);
