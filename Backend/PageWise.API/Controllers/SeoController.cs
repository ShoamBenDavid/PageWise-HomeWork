using Microsoft.AspNetCore.Mvc;
using PageWise.Core.DTOs;
using PageWise.Core.Interfaces;

namespace PageWise.API.Controllers;

/// <summary>
/// API Controller for SEO-related operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SeoController : ControllerBase
{
    private readonly IBlogService _blogService;
    private readonly ILogger<SeoController> _logger;
    private readonly IConfiguration _configuration;

    public SeoController(
        IBlogService blogService,
        ILogger<SeoController> logger,
        IConfiguration configuration)
    {
        _blogService = blogService;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Get SEO metadata for a blog post
    /// </summary>
    /// <param name="slug">Post slug</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>SEO metadata</returns>
    [HttpGet("post/{slug}")]
    [ProducesResponseType(typeof(SeoMetadataDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SeoMetadataDto>> GetPostSeoMetadata(
        string slug,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("API: GetPostSeoMetadata called for slug={Slug}", slug);

        var post = await _blogService.GetBlogPostBySlugAsync(slug, cancellationToken);
        
        if (post == null)
        {
            return NotFound(new { message = "Post not found" });
        }

        var baseUrl = _configuration["Seo:BaseUrl"] ?? "https://pagewise.com";

        return Ok(new SeoMetadataDto
        {
            Title = post.MetaTitle ?? $"{post.TitleHebrew} | PageWise",
            Description = post.MetaDescription ?? post.ExcerptHebrew,
            Keywords = post.MetaKeywords ?? string.Empty,
            CanonicalUrl = $"{baseUrl}/blog/{slug}",
            OgImage = post.FeaturedImageUrl ?? $"{baseUrl}/assets/images/og-default.jpg"
        });
    }

    /// <summary>
    /// Get default SEO metadata for blog listing page
    /// </summary>
    /// <returns>Default SEO metadata</returns>
    [HttpGet("blog")]
    [ProducesResponseType(typeof(SeoMetadataDto), StatusCodes.Status200OK)]
    public ActionResult<SeoMetadataDto> GetBlogSeoMetadata()
    {
        _logger.LogInformation("API: GetBlogSeoMetadata called");

        var baseUrl = _configuration["Seo:BaseUrl"] ?? "https://pagewise.com";

        return Ok(new SeoMetadataDto
        {
            Title = _configuration["Seo:Blog:Title"] ?? "בלוג | PageWise",
            Description = _configuration["Seo:Blog:Description"] ?? "קראו את המאמרים האחרונים שלנו בנושאי טכנולוגיה, עיצוב, עסקים ושיווק",
            Keywords = _configuration["Seo:Blog:Keywords"] ?? "בלוג, טכנולוגיה, עיצוב, עסקים, שיווק",
            CanonicalUrl = $"{baseUrl}/blog",
            OgImage = $"{baseUrl}/assets/images/og-blog.jpg"
        });
    }
}

