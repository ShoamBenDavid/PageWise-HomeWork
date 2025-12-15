namespace PageWise.Core.DTOs;

/// <summary>
/// Data Transfer Object for blog post list items
/// </summary>
public record BlogPostListDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string TitleHebrew { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Excerpt { get; init; } = string.Empty;
    public string ExcerptHebrew { get; init; } = string.Empty;
    public string? FeaturedImageUrl { get; init; }
    public DateTime PublishedAt { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public string CategoryNameHebrew { get; init; } = string.Empty;
    public string AuthorName { get; init; } = string.Empty;
}

/// <summary>
/// Data Transfer Object for blog post detail view
/// </summary>
public record BlogPostDetailDto : BlogPostListDto
{
    public string Content { get; init; } = string.Empty;
    public string ContentHebrew { get; init; } = string.Empty;
    public string? MetaTitle { get; init; }
    public string? MetaDescription { get; init; }
    public string? MetaKeywords { get; init; }
    public int ViewCount { get; init; }
    public string? AuthorAvatarUrl { get; init; }
    public string? AuthorBio { get; init; }
}

/// <summary>
/// Data Transfer Object for SEO metadata
/// </summary>
public record SeoMetadataDto
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Keywords { get; init; } = string.Empty;
    public string CanonicalUrl { get; init; } = string.Empty;
    public string OgImage { get; init; } = string.Empty;
}

