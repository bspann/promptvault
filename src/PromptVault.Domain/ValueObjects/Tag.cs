namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Represents a tag for organizing prompts.
/// Tags are normalized to lowercase slugs for consistent matching.
/// </summary>
public readonly record struct Tag
{
    /// <summary>
    /// The display value of the tag (trimmed but preserves original casing).
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// The normalized slug version (lowercase, spaces and underscores become hyphens).
    /// Used for matching and deduplication.
    /// </summary>
    public string Slug { get; }

    public Tag(string value)
    {
        // Validate: can't be empty
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Tag cannot be empty", nameof(value));

        // Validate: can't be too long
        if (value.Length > 50)
            throw new ArgumentException("Tag cannot exceed 50 characters", nameof(value));

        Value = value.Trim();
        Slug = Slugify(Value);
    }

    /// <summary>
    /// Converts a tag value into a URL-friendly slug.
    /// "Machine Learning" -> "machine-learning"
    /// </summary>
    private static string Slugify(string input)
    {
        return input
            .ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("_", "-");
    }

    // Allow using Tag where string is expected
    public static implicit operator string(Tag tag) => tag.Value;

    public override string ToString() => Value;
}
