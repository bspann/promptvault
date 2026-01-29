using PromptVault.Domain.Entities;

namespace PromptVault.Application.DTOs;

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
                ? prompt.Versions.Select(PromptVersionDto.FromEntity).ToList()
                : null
        );
    }
}

public record PromptVersionDto(
    Guid Id,
    int VersionNumber,
    string Content,
    DateTime CreatedAt,
    string? CreatedBy
)
{
    public static PromptVersionDto FromEntity(PromptVersion v) => new(
        v.Id, v.VersionNumber, v.Content, v.CreatedAt, v.CreatedBy
    );
}