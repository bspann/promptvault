using PromptVault.Domain.Entities;

namespace PromptVault.Application.DTOs;

/// <summary>
/// Data Transfer Object for Prompt.
/// Used to transfer prompt data out of the Application layer.
/// </summary>
public record PromptDto(
    Guid Id,
    string Title,
    string Content,
    string ModelType,
    List<string> Tags,
    int VersionCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<PromptVersionDto>? Versions = null
)
{
    /// <summary>
    /// Creates a DTO from a domain entity.
    /// </summary>
    public static PromptDto FromEntity(Prompt prompt, bool includeVersions = false)
    {
        return new PromptDto(
            prompt.Id,
            prompt.Title,
            prompt.Content,
            prompt.ModelType.Value,
            prompt.Tags.Select(t => t.Value).ToList(),
            prompt.Versions.Count,
            prompt.CreatedAt,
            prompt.UpdatedAt,
            includeVersions
                ? prompt.Versions
                    .Select(PromptVersionDto.FromEntity)
                    .OrderByDescending(v => v.VersionNumber)
                    .ToList()
                : null
        );
    }
}

/// <summary>
/// Data Transfer Object for PromptVersion.
/// </summary>
public record PromptVersionDto(
    Guid Id,
    int VersionNumber,
    string Content,
    DateTime CreatedAt,
    string? CreatedBy
)
{
    public static PromptVersionDto FromEntity(PromptVersion version)
    {
        return new PromptVersionDto(
            version.Id,
            version.VersionNumber,
            version.Content,
            version.CreatedAt,
            version.CreatedBy
        );
    }
}

/// <summary>
/// Paginated result container.
/// </summary>
public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize
)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}
