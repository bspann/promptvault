using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Entities;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Repositories;

public class PromptRepository : IPromptRepository
{
    private readonly AppDbContext _context;

    public PromptRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Prompt?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Prompts
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Prompt?> GetByIdWithVersionsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Prompts
            .Include(p => p.Versions)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<List<Prompt>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Prompts
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Prompt>> GetByTagAsync(string tag, CancellationToken cancellationToken = default)
    {
        var normalizedTag = tag.ToLowerInvariant();

        // Note: This searches the JSON column. For better performance at scale,
        // consider a separate PromptTags join table.
        return await _context.Prompts
            .Where(p => EF.Functions.Like(
                EF.Property<string>(p, "Tags"),
                $"%\"{normalizedTag}\"%"))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Prompt>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var lowerQuery = query.ToLowerInvariant();

        return await _context.Prompts
            .Where(p =>
                p.Title.ToLower().Contains(lowerQuery) ||
                p.Content.ToLower().Contains(lowerQuery))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<Prompt> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        string? tag = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Prompts.AsQueryable();

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearch = searchTerm.ToLowerInvariant();
            query = query.Where(p =>
                p.Title.ToLower().Contains(lowerSearch) ||
                p.Content.ToLower().Contains(lowerSearch));
        }

        // Apply tag filter
        if (!string.IsNullOrWhiteSpace(tag))
        {
            var normalizedTag = tag.ToLowerInvariant();
            query = query.Where(p => EF.Functions.Like(
                EF.Property<string>(p, "Tags"),
                $"%\"{normalizedTag}\"%"));
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply pagination
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(Prompt prompt, CancellationToken cancellationToken = default)
    {
        await _context.Prompts.AddAsync(prompt, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Prompt prompt, CancellationToken cancellationToken = default)
    {
        _context.Prompts.Update(prompt);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var prompt = await GetByIdAsync(id, cancellationToken);
        if (prompt != null)
        {
            _context.Prompts.Remove(prompt);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Prompts.AnyAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<bool> TitleExistsAsync(string title, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Prompts.Where(p => p.Title == title);

        if (excludeId.HasValue)
        {
            query = query.Where(p => p.Id != excludeId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }
}
