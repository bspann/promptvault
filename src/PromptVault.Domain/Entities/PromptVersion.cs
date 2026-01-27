namespace PromptVault.Domain.Entities;

public class PromptVersion
{
    public Guid Id { get; private set; }
    public Guid PromptId { get; private set; }
    public int VersionNumber { get; private set; }
    public string Content { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public string? CreatedBy { get; private set; }

    private PromptVersion() { } // EF Core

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