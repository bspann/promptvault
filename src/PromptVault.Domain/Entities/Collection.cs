namespace PromptVault.Domain.Entities;

/// <summary>
/// Represents a collection of prompts (like a folder or playlist).
/// Collections can be public or private.
/// </summary>
public class Collection
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsPublic { get; private set; }
    public Guid OwnerId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // We store prompt IDs, not full Prompt entities
    // This avoids loading all prompts when loading a collection
    private readonly List<Guid> _promptIds = new();
    
    /// <summary>
    /// IDs of prompts in this collection. Read-only to external code.
    /// </summary>
    public IReadOnlyCollection<Guid> PromptIds => _promptIds.AsReadOnly();

    // EF Core constructor
    private Collection() { }

    public Collection(string name, Guid ownerId, string? description = null, bool isPublic = false)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));
        if (name.Length > 100)
            throw new ArgumentException("Name cannot exceed 100 characters", nameof(name));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description?.Trim();
        IsPublic = isPublic;
        OwnerId = ownerId;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Renames this collection.
    /// </summary>
    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Name is required", nameof(newName));

        Name = newName.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the description.
    /// </summary>
    public void UpdateDescription(string? description)
    {
        Description = description?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds a prompt to this collection. Idempotent - adding twice has no effect.
    /// </summary>
    public void AddPrompt(Guid promptId)
    {
        if (_promptIds.Contains(promptId))
            return;

        _promptIds.Add(promptId);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Removes a prompt from this collection.
    /// </summary>
    public void RemovePrompt(Guid promptId)
    {
        if (_promptIds.Remove(promptId))
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Makes this collection visible to everyone.
    /// </summary>
    public void MakePublic()
    {
        if (!IsPublic)
        {
            IsPublic = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Makes this collection visible only to the owner.
    /// </summary>
    public void MakePrivate()
    {
        if (IsPublic)
        {
            IsPublic = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
