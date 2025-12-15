using Microsoft.EntityFrameworkCore;
using PageWise.Core.DTOs;
using PageWise.Core.Entities;
using PageWise.Core.Interfaces;
using PageWise.Infrastructure.Data;

namespace PageWise.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for user operations
/// </summary>
public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(PageWiseDbContext context) : base(context)
    {
    }

    public async Task<UserHeaderDto?> GetCurrentUserHeaderAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (!userId.HasValue)
        {
            return new UserHeaderDto
            {
                Id = 0,
                FullName = string.Empty,
                AvatarUrl = null,
                IsLoggedIn = false
            };
        }

        var user = await _dbSet
            .Where(u => u.Id == userId.Value && u.IsActive)
            .Select(u => new UserHeaderDto
            {
                Id = u.Id,
                FullName = u.FirstName + " " + u.LastName,
                AvatarUrl = u.AvatarUrl,
                IsLoggedIn = true
            })
            .FirstOrDefaultAsync(cancellationToken);

        return user ?? new UserHeaderDto
        {
            Id = 0,
            FullName = string.Empty,
            AvatarUrl = null,
            IsLoggedIn = false
        };
    }

    public async Task<UserDto?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(u => u.Email == email && u.IsActive)
            .Select(u => new UserDto
            {
                Id = u.Id,
                FullName = u.FirstName + " " + u.LastName,
                Email = u.Email,
                AvatarUrl = u.AvatarUrl,
                Bio = u.Bio
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}

