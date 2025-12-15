using Microsoft.EntityFrameworkCore;
using PageWise.Core.Entities;

namespace PageWise.Infrastructure.Data;

/// <summary>
/// Entity Framework DbContext for PageWise application
/// </summary>
public class PageWiseDbContext : DbContext
{
    public PageWiseDbContext(DbContextOptions<PageWiseDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NameHebrew).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        // BlogPost configuration
        modelBuilder.Entity<BlogPost>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.TitleHebrew).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Excerpt).HasMaxLength(500);
            entity.Property(e => e.ExcerptHebrew).HasMaxLength(500);
            entity.HasIndex(e => e.Slug).IsUnique();
            
            entity.HasOne(e => e.Author)
                .WithMany(u => u.BlogPosts)
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.Category)
                .WithMany(c => c.BlogPosts)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Users
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FirstName = "יוסי",
                LastName = "כהן",
                Email = "yossi@pagewise.com",
                AvatarUrl = "/assets/images/avatars/author1.jpg",
                Bio = "כותב תוכן ומומחה לטכנולוגיה",
                CreatedAt = new DateTime(2024, 1, 1),
                IsActive = true
            },
            new User
            {
                Id = 2,
                FirstName = "שרה",
                LastName = "לוי",
                Email = "sarah@pagewise.com",
                AvatarUrl = "/assets/images/avatars/author2.jpg",
                Bio = "עורכת ראשית ומומחית SEO",
                CreatedAt = new DateTime(2024, 1, 1),
                IsActive = true
            }
        );

        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Id = 1,
                Name = "Technology",
                NameHebrew = "טכנולוגיה",
                Description = "Articles about technology",
                Slug = "technology",
                CreatedAt = new DateTime(2024, 1, 1),
                IsActive = true
            },
            new Category
            {
                Id = 2,
                Name = "Design",
                NameHebrew = "עיצוב",
                Description = "Articles about design",
                Slug = "design",
                CreatedAt = new DateTime(2024, 1, 1),
                IsActive = true
            },
            new Category
            {
                Id = 3,
                Name = "Business",
                NameHebrew = "עסקים",
                Description = "Articles about business",
                Slug = "business",
                CreatedAt = new DateTime(2024, 1, 1),
                IsActive = true
            },
            new Category
            {
                Id = 4,
                Name = "Marketing",
                NameHebrew = "שיווק",
                Description = "Articles about marketing",
                Slug = "marketing",
                CreatedAt = new DateTime(2024, 1, 1),
                IsActive = true
            }
        );

        // Seed Blog Posts
        modelBuilder.Entity<BlogPost>().HasData(
            new BlogPost
            {
                Id = 1,
                Title = "Getting Started with Angular 19",
                TitleHebrew = "כותרת",
                Slug = "getting-started-angular-19",
                Excerpt = "Learn the basics of Angular 19",
                ExcerptHebrew = "המשימה שלנו היא לצמצם את הפער בין הצורך למציאות",
                Content = "Full article content here...",
                ContentHebrew = "תוכן המאמר המלא כאן...",
                FeaturedImageUrl = "/assets/images/blog/post1.jpg",
                MetaTitle = "Getting Started with Angular 19 | PageWise",
                MetaDescription = "Learn the basics of Angular 19 and start building modern web applications",
                MetaKeywords = "angular, angular 19, web development, frontend",
                AuthorId = 1,
                CategoryId = 1,
                PublishedAt = new DateTime(2024, 12, 1),
                CreatedAt = new DateTime(2024, 12, 1),
                ViewCount = 150,
                IsActive = true
            },
            new BlogPost
            {
                Id = 2,
                Title = "Modern UI Design Principles",
                TitleHebrew = "כותרת",
                Slug = "modern-ui-design-principles",
                Excerpt = "Best practices for modern UI",
                ExcerptHebrew = "המשימה שלנו היא לצמצם את הפער בין הצורך למציאות",
                Content = "Full article content here...",
                ContentHebrew = "תוכן המאמר המלא כאן...",
                FeaturedImageUrl = "/assets/images/blog/post2.jpg",
                MetaTitle = "Modern UI Design Principles | PageWise",
                MetaDescription = "Learn modern UI design principles for better user experience",
                MetaKeywords = "ui design, ux, user experience, design principles",
                AuthorId = 2,
                CategoryId = 2,
                PublishedAt = new DateTime(2024, 12, 5),
                CreatedAt = new DateTime(2024, 12, 5),
                ViewCount = 89,
                IsActive = true
            },
            new BlogPost
            {
                Id = 3,
                Title = "Building Scalable APIs",
                TitleHebrew = "כותרת",
                Slug = "building-scalable-apis",
                Excerpt = "How to build APIs that scale",
                ExcerptHebrew = "המשימה שלנו היא לצמצם את הפער בין הצורך למציאות",
                Content = "Full article content here...",
                ContentHebrew = "תוכן המאמר המלא כאן...",
                FeaturedImageUrl = "/assets/images/blog/post3.jpg",
                MetaTitle = "Building Scalable APIs | PageWise",
                MetaDescription = "Learn how to build APIs that can handle millions of requests",
                MetaKeywords = "api, rest api, scalability, backend",
                AuthorId = 1,
                CategoryId = 1,
                PublishedAt = new DateTime(2024, 12, 8),
                CreatedAt = new DateTime(2024, 12, 8),
                ViewCount = 234,
                IsActive = true
            },
            new BlogPost
            {
                Id = 4,
                Title = "SEO Best Practices 2024",
                TitleHebrew = "כותרת",
                Slug = "seo-best-practices-2024",
                Excerpt = "Latest SEO strategies",
                ExcerptHebrew = "המשימה שלנו היא לצמצם את הפער בין הצורך למציאות",
                Content = "Full article content here...",
                ContentHebrew = "תוכן המאמר המלא כאן...",
                FeaturedImageUrl = "/assets/images/blog/post4.jpg",
                MetaTitle = "SEO Best Practices 2024 | PageWise",
                MetaDescription = "Stay ahead with the latest SEO best practices for 2024",
                MetaKeywords = "seo, search engine optimization, google, ranking",
                AuthorId = 2,
                CategoryId = 4,
                PublishedAt = new DateTime(2024, 12, 10),
                CreatedAt = new DateTime(2024, 12, 10),
                ViewCount = 312,
                IsActive = true
            },
            new BlogPost
            {
                Id = 5,
                Title = "Startup Growth Strategies",
                TitleHebrew = "כותרת",
                Slug = "startup-growth-strategies",
                Excerpt = "Proven strategies for startups",
                ExcerptHebrew = "המשימה שלנו היא לצמצם את הפער בין הצורך למציאות",
                Content = "Full article content here...",
                ContentHebrew = "תוכן המאמר המלא כאן...",
                FeaturedImageUrl = "/assets/images/blog/post5.jpg",
                MetaTitle = "Startup Growth Strategies | PageWise",
                MetaDescription = "Proven strategies to grow your startup quickly",
                MetaKeywords = "startup, growth, business, entrepreneurship",
                AuthorId = 1,
                CategoryId = 3,
                PublishedAt = new DateTime(2024, 12, 12),
                CreatedAt = new DateTime(2024, 12, 12),
                ViewCount = 178,
                IsActive = true
            },
            new BlogPost
            {
                Id = 6,
                Title = "Color Theory in Web Design",
                TitleHebrew = "כותרת",
                Slug = "color-theory-web-design",
                Excerpt = "Understanding color for web",
                ExcerptHebrew = "המשימה שלנו היא לצמצם את הפער בין הצורך למציאות",
                Content = "Full article content here...",
                ContentHebrew = "תוכן המאמר המלא כאן...",
                FeaturedImageUrl = "/assets/images/blog/post6.jpg",
                MetaTitle = "Color Theory in Web Design | PageWise",
                MetaDescription = "Master color theory to create beautiful web designs",
                MetaKeywords = "color theory, web design, colors, design",
                AuthorId = 2,
                CategoryId = 2,
                PublishedAt = new DateTime(2024, 12, 14),
                CreatedAt = new DateTime(2024, 12, 14),
                ViewCount = 95,
                IsActive = true
            }
        );
    }
}

