namespace GithubApi.Models;

public sealed class ReleaseAsset
{
    public required int Id { get; init; }
    public required string Url { get; init; }
    public required string Name { get; init; }
    public required int Size { get; init; }
    public required string? Label { get; init; }
    public required string ContentType { get; init; }
    public required string CreatedAt { get; init; }
    public required string UpdatedAt { get; init; }
    public required Account Uploader { get; init; }
}
