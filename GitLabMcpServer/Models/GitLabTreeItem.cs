using System.Text.Json.Serialization;

namespace GitLabMcpServer.Models;

/// <summary>
/// Representa um item (arquivo ou diretório) na árvore de um repositório GitLab
/// </summary>
public sealed record GitLabTreeItem
{
    /// <summary>
    /// ID do objeto
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Nome do arquivo ou diretório
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Tipo do item: "tree" (diretório) ou "blob" (arquivo)
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// Caminho completo do item no repositório
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>
    /// Modo do arquivo (permissões Unix)
    /// </summary>
    [JsonPropertyName("mode")]
    public string? Mode { get; init; }
}
