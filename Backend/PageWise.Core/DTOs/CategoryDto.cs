namespace PageWise.Core.DTOs;

/// <summary>
/// Data Transfer Object for category
/// </summary>
public record CategoryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string NameHebrew { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public int PostCount { get; init; }
}

