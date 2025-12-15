namespace PageWise.Core.Entities;

/// <summary>
/// User entity representing blog authors and readers
/// </summary>
public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    
    // Navigation properties
    public virtual ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();
    
    // Computed property
    public string FullName => $"{FirstName} {LastName}";
}

