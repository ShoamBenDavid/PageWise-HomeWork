using PageWise.Core.DTOs;
using PageWise.Core.Entities;

namespace PageWise.Core.Interfaces;

/// <summary>
/// Repository interface for blog post operations
/// </summary>
public interface IBlogPostRepository : IRepository<BlogPost>
{
    Task<PaginatedResult<BlogPostListDto>> GetPaginatedPostsAsync(
        PaginationRequest request,
        int? categoryId = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default);
    
    Task<BlogPostDetailDto?> GetPostBySlugAsync(string slug, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<BlogPostListDto>> GetRecentPostsAsync(int count = 5, CancellationToken cancellationToken = default);
    
    Task IncrementViewCountAsync(int postId, CancellationToken cancellationToken = default);
}

