using PromptVault.Application.DTOs;

namespace PromptVault.API.Contracts.Responses;

/// <summary>
/// API response for a prompt.
/// </summary>
public record PromptResponse(
    Guid Id,
    string Title,
    string Content,
    string ModelType,
    List<string> Tags,
    int VersionCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<PromptVersionResponse>? Versions = null
)
{
    public static PromptResponse FromDto(PromptDto dto) => new(
        dto.Id,
        dto.Title,
        dto.Content,
        dto.ModelType,
        dto.Tags,
        dto.VersionCount,
        dto.CreatedAt,
        dto.UpdatedAt,
        dto.Versions?.Select(PromptVersionResponse.FromDto).ToList()
    );
}

public record PromptVersionResponse(
    Guid Id,
    int VersionNumber,
    string Content,
    DateTime CreatedAt,
    string? CreatedBy
)
{
    public static PromptVersionResponse FromDto(PromptVersionDto dto) => new(
        dto.Id,
        dto.VersionNumber,
        dto.Content,
        dto.CreatedAt,
        dto.CreatedBy
    );
}

public record CreatePromptResponse(Guid Id);

public record PagedResponse<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages,
    bool HasNextPage,
    bool HasPreviousPage
);
