using Microsoft.Extensions.Logging;
using PageWise.Core.DTOs;
using PageWise.Core.Interfaces;

namespace PageWise.Infrastructure.Services;

/// <summary>
/// Service implementation for blog operations with logging
/// </summary>
public class BlogService : IBlogService
{
    private readonly IBlogPostRepository _blogPostRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<BlogService> _logger;

    public BlogService(
        IBlogPostRepository blogPostRepository,
        ICategoryRepository categoryRepository,
        IUserRepository userRepository,
        ILogger<BlogService> logger)
    {
        _blogPostRepository = blogPostRepository;
        _categoryRepository = categoryRepository;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<PaginatedResult<BlogPostListDto>> GetBlogPostsAsync(
        int pageNumber = 1,
        int pageSize = 6,
        int? categoryId = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Fetching blog posts - Page: {PageNumber}, Size: {PageSize}, Category: {CategoryId}, Search: {SearchTerm}",
            pageNumber, pageSize, categoryId, searchTerm);

        try
        {
            var request = new PaginationRequest { PageNumber = pageNumber, PageSize = pageSize };
            var result = await _blogPostRepository.GetPaginatedPostsAsync(request, categoryId, searchTerm, cancellationToken);
            
            _logger.LogInformation("Successfully fetched {Count} blog posts out of {Total} total", 
                result.Items.Count(), result.TotalCount);

            // Google Analytics tracking (commented for example)
            // await _analyticsService.TrackEventAsync("blog_list_view", new { page = pageNumber, category = categoryId });

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching blog posts");
            throw;
        }
    }

    public async Task<BlogPostDetailDto?> GetBlogPostBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching blog post by slug: {Slug}", slug);

        try
        {
            var post = await _blogPostRepository.GetPostBySlugAsync(slug, cancellationToken);
            
            if (post == null)
            {
                _logger.LogWarning("Blog post not found for slug: {Slug}", slug);
                return null;
            }

            _logger.LogInformation("Successfully fetched blog post: {Title}", post.Title);

            // Google Analytics tracking (commented for example)
            // await _analyticsService.TrackEventAsync("blog_post_view", new { slug, title = post.Title });

            return post;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching blog post by slug: {Slug}", slug);
            throw;
        }
    }

    public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching all categories");

        try
        {
            var categories = await _categoryRepository.GetCategoriesWithPostCountAsync(cancellationToken);
            _logger.LogInformation("Successfully fetched {Count} categories", categories.Count());
            return categories;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching categories");
            throw;
        }
    }

    public async Task<UserHeaderDto> GetUserHeaderDataAsync(int? userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching user header data for userId: {UserId}", userId);

        try
        {
            var userData = await _userRepository.GetCurrentUserHeaderAsync(userId, cancellationToken);
            return userData ?? new UserHeaderDto { IsLoggedIn = false };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user header data");
            throw;
        }
    }

    public async Task TrackPostViewAsync(int postId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Tracking view for post: {PostId}", postId);

        try
        {
            await _blogPostRepository.IncrementViewCountAsync(postId, cancellationToken);
            
            // Google Analytics tracking (commented for example)
            // await _analyticsService.TrackEventAsync("blog_post_read", new { postId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error tracking post view for postId: {PostId}", postId);
            // Don't throw - view tracking is not critical
        }
    }
}

