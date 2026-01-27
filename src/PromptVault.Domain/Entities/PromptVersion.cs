namespace PromptVault.Domain.Entities;

/// <summary>
/// Represents a historical version of a prompt's content.
/// Versions are immutable once created - they're a record of what was.
/// </summary>
public class PromptVersion
{
    public Guid Id { get; private set; }
    public Guid PromptId { get; private set; }
    public int VersionNumber { get; private set; }
    public string Content { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public string? CreatedBy { get; private set; }

    // EF Core constructor
    private PromptVersion() { }

    /// <summary>
    /// Creates a new version. This is internal because only Prompt should create versions.
    /// </summary>
    internal PromptVersion(Prompt prompt, int versionNumber, string content, string? createdBy = null)
    {
        Id = Guid.NewGuid();
        PromptId = prompt.Id;
        VersionNumber = versionNumber;
        Content = content;
        CreatedAt = DateTime.UtcNow;
        CreatedBy = createdBy;
    }
}
