using PageWise.Core.DTOs;
using PageWise.Core.Entities;

namespace PageWise.Core.Interfaces;

/// <summary>
/// Repository interface for user operations
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<UserHeaderDto?> GetCurrentUserHeaderAsync(int? userId, CancellationToken cancellationToken = default);
    Task<UserDto?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);
}

