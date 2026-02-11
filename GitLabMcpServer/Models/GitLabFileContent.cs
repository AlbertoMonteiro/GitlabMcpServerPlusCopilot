using System.Text.Json.Serialization;

namespace GitLabMcpServer.Models;

/// <summary>
/// Representa o conteúdo de um arquivo do repositório GitLab
/// </summary>
public sealed record GitLabFileContent
{
    [JsonPropertyName("file_name")]
    public string? FileName { get; init; }

    [JsonPropertyName("file_path")]
    public string? FilePath { get; init; }

    [JsonPropertyName("size")]
    public int Size { get; init; }

    [JsonPropertyName("encoding")]
    public string? Encoding { get; init; }

    [JsonPropertyName("content")]
    public string? Content { get; init; }

    [JsonPropertyName("content_sha256")]
    public string? ContentSha256 { get; init; }

    [JsonPropertyName("ref")]
    public string? Ref { get; init; }

    [JsonPropertyName("blob_id")]
    public string? BlobId { get; init; }

    [JsonPropertyName("commit_id")]
    public string? CommitId { get; init; }

    [JsonPropertyName("last_commit_id")]
    public string? LastCommitId { get; init; }
}
