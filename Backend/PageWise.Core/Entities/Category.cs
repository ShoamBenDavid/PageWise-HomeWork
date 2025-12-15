namespace PageWise.Core.Entities;

/// <summary>
/// Category entity for blog post classification
/// </summary>
public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string NameHebrew { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Slug { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();
}

