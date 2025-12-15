using Microsoft.AspNetCore.Mvc;
using PageWise.Core.DTOs;
using PageWise.Core.Interfaces;

namespace PageWise.API.Controllers;

/// <summary>
/// API Controller for blog operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BlogController : ControllerBase
{
    private readonly IBlogService _blogService;
    private readonly ILogger<BlogController> _logger;

    public BlogController(IBlogService blogService, ILogger<BlogController> logger)
    {
        _blogService = blogService;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated list of blog posts
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Number of items per page (default: 6)</param>
    /// <param name="categoryId">Optional category filter</param>
    /// <param name="search">Optional search term</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of blog posts</returns>
    [HttpGet("posts")]
    [ProducesResponseType(typeof(PaginatedResult<BlogPostListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResult<BlogPostListDto>>> GetPosts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 6,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("API: GetPosts called with page={Page}, pageSize={PageSize}, categoryId={CategoryId}, search={Search}",
            page, pageSize, categoryId, search);

        // Google Analytics event tracking (commented for example)
        // Track page view: gtag('event', 'page_view', { page_title: 'Blog List', page_path: '/blog' });

        var result = await _blogService.GetBlogPostsAsync(page, pageSize, categoryId, search, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a single blog post by slug
    /// </summary>
    /// <param name="slug">URL-friendly post identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Blog post details</returns>
    [HttpGet("posts/{slug}")]
    [ProducesResponseType(typeof(BlogPostDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BlogPostDetailDto>> GetPostBySlug(
        string slug,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("API: GetPostBySlug called with slug={Slug}", slug);

        // Google Analytics event tracking (commented for example)
        // Track article view: gtag('event', 'view_item', { item_id: slug, content_type: 'article' });

        var post = await _blogService.GetBlogPostBySlugAsync(slug, cancellationToken);
        
        if (post == null)
        {
            _logger.LogWarning("API: Post not found for slug={Slug}", slug);
            return NotFound(new { message = "Post not found" });
        }

        // Track the view
        await _blogService.TrackPostViewAsync(post.Id, cancellationToken);

        return Ok(post);
    }

    /// <summary>
    /// Get all categories
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of categories with post counts</returns>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("API: GetCategories called");

        var categories = await _blogService.GetCategoriesAsync(cancellationToken);
        return Ok(categories);
    }

    /// <summary>
    /// Get user header data
    /// </summary>
    /// <param name="userId">Optional user ID (for authenticated users)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>User header information</returns>
    [HttpGet("user/header")]
    [ProducesResponseType(typeof(UserHeaderDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserHeaderDto>> GetUserHeader(
        [FromQuery] int? userId = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("API: GetUserHeader called with userId={UserId}", userId);

        var userData = await _blogService.GetUserHeaderDataAsync(userId, cancellationToken);
        return Ok(userData);
    }

    /// <summary>
    /// Get page data for blog listing (combines user header and categories)
    /// </summary>
    /// <param name="userId">Optional user ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Combined page data</returns>
    [HttpGet("page-data")]
    [ProducesResponseType(typeof(BlogPageDataDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BlogPageDataDto>> GetPageData(
        [FromQuery] int? userId = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("API: GetPageData called");

        // Google Analytics event tracking (commented for example)
        // Track page data load: gtag('event', 'timing_complete', { name: 'load', value: Date.now() });

        var userHeaderTask = _blogService.GetUserHeaderDataAsync(userId, cancellationToken);
        var categoriesTask = _blogService.GetCategoriesAsync(cancellationToken);

        await Task.WhenAll(userHeaderTask, categoriesTask);

        return Ok(new BlogPageDataDto
        {
            UserHeader = await userHeaderTask,
            Categories = await categoriesTask
        });
    }
}

/// <summary>
/// Combined data for blog page initialization
/// </summary>
public record BlogPageDataDto
{
    public UserHeaderDto UserHeader { get; init; } = null!;
    public IEnumerable<CategoryDto> Categories { get; init; } = Enumerable.Empty<CategoryDto>();
}

