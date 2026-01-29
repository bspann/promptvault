using PromptVault.Domain.Entities;

namespace PromptVault.Application.Interfaces;

public interface IPromptRepository
{
    Task<Prompt?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Prompt?> GetByIdWithVersionsAsync(Guid id, CancellationToken ct = default);
    Task<List<Prompt>> SearchAsync(string query, CancellationToken ct = default);
    Task AddAsync(Prompt prompt, CancellationToken ct = default);
    Task UpdateAsync(Prompt prompt, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<bool> TitleExistsAsync(string title, Guid? excludeId = null, CancellationToken ct = default);
}