using PageWise.Core.DTOs;
using PageWise.Core.Entities;

namespace PageWise.Core.Interfaces;

/// <summary>
/// Repository interface for category operations
/// </summary>
public interface ICategoryRepository : IRepository<Category>
{
    Task<IEnumerable<CategoryDto>> GetCategoriesWithPostCountAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
}

