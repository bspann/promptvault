using PromptVault.Domain.Entities;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Repository interface for Collection aggregate operations.
/// </summary>
public interface ICollectionRepository
{
    Task<Collection?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Collection>> GetByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<Collection>> GetPublicAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Collection collection, CancellationToken cancellationToken = default);
    Task UpdateAsync(Collection collection, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
