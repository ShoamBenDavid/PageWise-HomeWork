using Microsoft.EntityFrameworkCore;
using PageWise.Core.DTOs;
using PageWise.Core.Entities;
using PageWise.Core.Interfaces;
using PageWise.Infrastructure.Data;

namespace PageWise.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for blog post operations
/// </summary>
public class BlogPostRepository : BaseRepository<BlogPost>, IBlogPostRepository
{
    public BlogPostRepository(PageWiseDbContext context) : base(context)
    {
    }

    public async Task<PaginatedResult<BlogPostListDto>> GetPaginatedPostsAsync(
        PaginationRequest request,
        int? categoryId = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(p => p.Author)
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .AsQueryable();

        // Apply category filter
        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(p => 
                p.Title.ToLower().Contains(term) || 
                p.TitleHebrew.Contains(term) ||
                p.Excerpt.ToLower().Contains(term) ||
                p.ExcerptHebrew.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var items = await query
            .OrderByDescending(p => p.PublishedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new BlogPostListDto
            {
                Id = p.Id,
                Title = p.Title,
                TitleHebrew = p.TitleHebrew,
                Slug = p.Slug,
                Excerpt = p.Excerpt,
                ExcerptHebrew = p.ExcerptHebrew,
                FeaturedImageUrl = p.FeaturedImageUrl,
                PublishedAt = p.PublishedAt,
                CategoryName = p.Category.Name,
                CategoryNameHebrew = p.Category.NameHebrew,
                AuthorName = p.Author.FirstName + " " + p.Author.LastName
            })
            .ToListAsync(cancellationToken);

        return new PaginatedResult<BlogPostListDto>
        {
            Items = items,
            CurrentPage = request.PageNumber,
            TotalPages = totalPages,
            TotalCount = totalCount,
            PageSize = request.PageSize
        };
    }

    public async Task<BlogPostDetailDto?> GetPostBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Author)
            .Include(p => p.Category)
            .Where(p => p.Slug == slug && p.IsActive)
            .Select(p => new BlogPostDetailDto
            {
                Id = p.Id,
                Title = p.Title,
                TitleHebrew = p.TitleHebrew,
                Slug = p.Slug,
                Excerpt = p.Excerpt,
                ExcerptHebrew = p.ExcerptHebrew,
                Content = p.Content,
                ContentHebrew = p.ContentHebrew,
                FeaturedImageUrl = p.FeaturedImageUrl,
                PublishedAt = p.PublishedAt,
                CategoryName = p.Category.Name,
                CategoryNameHebrew = p.Category.NameHebrew,
                AuthorName = p.Author.FirstName + " " + p.Author.LastName,
                AuthorAvatarUrl = p.Author.AvatarUrl,
                AuthorBio = p.Author.Bio,
                MetaTitle = p.MetaTitle,
                MetaDescription = p.MetaDescription,
                MetaKeywords = p.MetaKeywords,
                ViewCount = p.ViewCount
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<BlogPostListDto>> GetRecentPostsAsync(int count = 5, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Author)
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.PublishedAt)
            .Take(count)
            .Select(p => new BlogPostListDto
            {
                Id = p.Id,
                Title = p.Title,
                TitleHebrew = p.TitleHebrew,
                Slug = p.Slug,
                Excerpt = p.Excerpt,
                ExcerptHebrew = p.ExcerptHebrew,
                FeaturedImageUrl = p.FeaturedImageUrl,
                PublishedAt = p.PublishedAt,
                CategoryName = p.Category.Name,
                CategoryNameHebrew = p.Category.NameHebrew,
                AuthorName = p.Author.FirstName + " " + p.Author.LastName
            })
            .ToListAsync(cancellationToken);
    }

    public async Task IncrementViewCountAsync(int postId, CancellationToken cancellationToken = default)
    {
        var post = await _dbSet.FindAsync(new object[] { postId }, cancellationToken);
        if (post != null)
        {
            post.ViewCount++;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

