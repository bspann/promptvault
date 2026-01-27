using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Entities;

/// <summary>
/// Represents a stored AI prompt with versioning and tagging.
/// This is an aggregate root - all access to PromptVersions goes through here.
/// </summary>
public class Prompt
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    public ModelType ModelType { get; private set; }
    public Guid? OwnerId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Private backing field for versions - EF Core will use this
    private readonly List<PromptVersion> _versions = new();
    
    /// <summary>
    /// All versions of this prompt's content. Read-only to external code.
    /// </summary>
    public IReadOnlyCollection<PromptVersion> Versions => _versions.AsReadOnly();

    // Private backing field for tags
    private readonly List<Tag> _tags = new();
    
    /// <summary>
    /// Tags for organizing and searching prompts. Read-only to external code.
    /// </summary>
    public IReadOnlyCollection<Tag> Tags => _tags.AsReadOnly();

    // EF Core needs a parameterless constructor, but we make it private
    // so application code can't create invalid entities
    private Prompt() { }

    /// <summary>
    /// Creates a new prompt with an initial version.
    /// </summary>
    public Prompt(string title, string content, ModelType modelType, Guid? ownerId = null)
    {
        // Validate inputs - entities protect their own invariants
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content is required", nameof(content));

        Id = Guid.NewGuid();
        Title = title.Trim();
        Content = content;
        ModelType = modelType;
        OwnerId = ownerId;
        CreatedAt = DateTime.UtcNow;

        // Every prompt starts with version 1
        _versions.Add(new PromptVersion(this, 1, content));
    }

    /// <summary>
    /// Updates the prompt content. If content actually changed, creates a new version.
    /// </summary>
    /// <param name="newContent">The new content</param>
    /// <param name="updatedBy">Optional: who made this update (email, username, etc.)</param>
    public void UpdateContent(string newContent, string? updatedBy = null)
    {
        if (string.IsNullOrWhiteSpace(newContent))
            throw new ArgumentException("Content is required", nameof(newContent));

        // Don't create a version if nothing changed
        if (newContent == Content)
            return;

        Content = newContent;
        UpdatedAt = DateTime.UtcNow;

        // Auto-increment version number
        var nextVersion = _versions.Count > 0
            ? _versions.Max(v => v.VersionNumber) + 1
            : 1;

        _versions.Add(new PromptVersion(this, nextVersion, newContent, updatedBy));
    }

    /// <summary>
    /// Updates the prompt title.
    /// </summary>
    public void UpdateTitle(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
            throw new ArgumentException("Title is required", nameof(newTitle));

        Title = newTitle.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds a tag to this prompt. Duplicate tags (by slug) are ignored.
    /// </summary>
    public void AddTag(string tagValue)
    {
        // Tag constructor handles validation and normalization
        var tag = new Tag(tagValue);

        // Check for duplicates using the slug (case-insensitive match)
        if (_tags.Any(t => t.Slug == tag.Slug))
            return;

        _tags.Add(tag);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Removes a tag from this prompt.
    /// </summary>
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

    /// <summary>
    /// Removes all tags from this prompt.
    /// </summary>
    public void ClearTags()
    {
        if (_tags.Count > 0)
        {
            _tags.Clear();
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
