namespace PageWise.Core.DTOs;

/// <summary>
/// Data Transfer Object for user/author information
/// </summary>
public record UserDto
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public string? Bio { get; init; }
}

/// <summary>
/// Data Transfer Object for user displayed in header
/// </summary>
public record UserHeaderDto
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public bool IsLoggedIn { get; init; }
}

