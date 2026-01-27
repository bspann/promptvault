namespace PromptVault.Domain.Entities;

public class Prompt
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    public string ModelType { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<PromptVersion> _versions = new();
    public IReadOnlyCollection<PromptVersion> Versions => _versions.AsReadOnly();

    private readonly List<string> _tags = new();
    public IReadOnlyCollection<string> Tags => _tags.AsReadOnly();

    // EF Core needs this, but we make it private
    private Prompt() { }

    public Prompt(string title, string content, string modelType)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content is required", nameof(content));

        Id = Guid.NewGuid();
        Title = title.Trim();
        Content = content;
        ModelType = modelType ?? "gpt-4";
        CreatedAt = DateTime.UtcNow;

        // Initial version is always created
        _versions.Add(new PromptVersion(this, 1, content));
    }

    public void UpdateContent(string newContent, string? updatedBy = null)
    {
        if (string.IsNullOrWhiteSpace(newContent))
            throw new ArgumentException("Content is required", nameof(newContent));

        if (newContent == Content)
            return; // No change, no new version

        Content = newContent;
        UpdatedAt = DateTime.UtcNow;

        var nextVersion = _versions.Max(v => v.VersionNumber) + 1;
        _versions.Add(new PromptVersion(this, nextVersion, newContent, updatedBy));
    }

    public void AddTag(string tag)
    {
        var normalized = tag.Trim().ToLowerInvariant();
        if (!_tags.Contains(normalized))
            _tags.Add(normalized);
    }

    public void RemoveTag(string tag)
    {
        var normalized = tag.Trim().ToLowerInvariant();
        _tags.Remove(normalized);
    }
}