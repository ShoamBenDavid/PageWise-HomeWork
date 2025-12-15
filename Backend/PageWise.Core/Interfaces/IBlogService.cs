using PageWise.Core.DTOs;

namespace PageWise.Core.Interfaces;

/// <summary>
/// Service interface for blog operations
/// </summary>
public interface IBlogService
{
    Task<PaginatedResult<BlogPostListDto>> GetBlogPostsAsync(
        int pageNumber = 1,
        int pageSize = 6,
        int? categoryId = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default);
    
    Task<BlogPostDetailDto?> GetBlogPostBySlugAsync(string slug, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    
    Task<UserHeaderDto> GetUserHeaderDataAsync(int? userId, CancellationToken cancellationToken = default);
    
    Task TrackPostViewAsync(int postId, CancellationToken cancellationToken = default);
}

