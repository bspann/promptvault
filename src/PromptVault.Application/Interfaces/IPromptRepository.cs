using PromptVault.Domain.Entities;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Repository interface for Prompt aggregate operations.
/// Defined in Application layer, implemented in Infrastructure.
/// </summary>
public interface IPromptRepository
{
    /// <summary>
    /// Gets a prompt by its ID (without loading versions).
    /// </summary>
    Task<Prompt?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a prompt by its ID with all versions loaded.
    /// </summary>
    Task<Prompt?> GetByIdWithVersionsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all prompts (use with caution - consider pagination).
    /// </summary>
    Task<List<Prompt>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets prompts that have a specific tag.
    /// </summary>
    Task<List<Prompt>> GetByTagAsync(string tag, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches prompts by title or content.
    /// </summary>
    Task<List<Prompt>> SearchAsync(string query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets prompts with pagination.
    /// </summary>
    Task<(List<Prompt> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        string? tag = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new prompt.
    /// </summary>
    Task AddAsync(Prompt prompt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing prompt.
    /// </summary>
    Task UpdateAsync(Prompt prompt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a prompt by ID.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a prompt exists.
    /// </summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a title is already in use (optionally excluding a specific prompt).
    /// </summary>
    Task<bool> TitleExistsAsync(string title, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
