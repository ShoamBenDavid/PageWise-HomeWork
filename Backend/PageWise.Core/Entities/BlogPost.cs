namespace PageWise.Core.Entities;

/// <summary>
/// Blog post entity representing individual articles
/// </summary>
public class BlogPost : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string TitleHebrew { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string ExcerptHebrew { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentHebrew { get; set; } = string.Empty;
    public string? FeaturedImageUrl { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }
    public int ViewCount { get; set; } = 0;
    public DateTime PublishedAt { get; set; }
    
    // Foreign keys
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
    
    // Navigation properties
    public virtual User Author { get; set; } = null!;
    public virtual Category Category { get; set; } = null!;
}

