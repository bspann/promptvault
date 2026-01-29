using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Entities;

public class Prompt
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    public ModelType ModelType { get; private set; };
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<PromptVersion> _versions = new();
    public IReadOnlyCollection<PromptVersion> Versions => _versions.AsReadOnly();

    private readonly List<Tag> _tags = new();
    public IReadOnlyCollection<Tag> Tags => _tags.AsReadOnly();

    // EF Core needs this, but we make it private
    private Prompt() { }

    public Prompt(string title, string content, ModelType modelType)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content is required", nameof(content));

        Id = Guid.NewGuid();
        Title = title.Trim();
        Content = content;
        ModelType = modelType;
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

    public void AddTag(string tagValue)
    {
        var tag = new Tag(tagValue);

        if(_tags.Any(t => t.Slug == tag.Slug))
            return;
        
        _tags.Add(tag);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveTag(string tagValue)
    {
        var slug = new Tag(tagValue).Slug;
        var existing = _tags.FirstOrDefault(t => t.Slug == slug);

        if (existing.Value != null)
        {
            _tags.Remove(existing);
            UpdatedAt = DateTime.UtcNow;
        }
    }
}