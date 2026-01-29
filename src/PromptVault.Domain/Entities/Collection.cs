namespace PromptVault.Domain.Entities;

public class Collection
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsPublic { get; private set; }
    public Guid OwnerId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private readonly List<Guid> _promptIds = new();
    public IReadOnlyCollection<Guid> PromptIds => _promptIds.AsReadOnly();

    private Collection() { }

    public Collection(string name, Guid ownerId, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description?.Trim();
        OwnerId = ownerId;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddPrompt(Guid promptId)
    {
        if (!_promptIds.Contains(promptId))
            _promptIds.Add(promptId);
    }

    public void RemovePrompt(Guid promptId)
    {
        _promptIds.Remove(promptId);
    }

    public void MakePublic() => IsPublic = true;
    public void MakePrivate() => IsPublic = false;
}