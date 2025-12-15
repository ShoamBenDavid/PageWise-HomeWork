using Microsoft.EntityFrameworkCore;
using PageWise.Core.DTOs;
using PageWise.Core.Entities;
using PageWise.Core.Interfaces;
using PageWise.Infrastructure.Data;

namespace PageWise.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for category operations
/// </summary>
public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(PageWiseDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<CategoryDto>> GetCategoriesWithPostCountAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.IsActive)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                NameHebrew = c.NameHebrew,
                Slug = c.Slug,
                PostCount = c.BlogPosts.Count(p => p.IsActive)
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.Slug == slug && c.IsActive)
            .FirstOrDefaultAsync(cancellationToken);
    }
}

