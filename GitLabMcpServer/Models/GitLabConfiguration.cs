namespace GitLabMcpServer.Models;

/// <summary>
/// Configuração para conexão com a API do GitLab
/// </summary>
public sealed record GitLabConfiguration
{
    /// <summary>
    /// URL base da instância do GitLab (ex: https://gitlab.com)
    /// </summary>
    public required string BaseUrl { get; init; }

    /// <summary>
    /// Token de acesso pessoal do GitLab (Personal Access Token)
    /// </summary>
    public required string AccessToken { get; init; }

    /// <summary>
    /// Timeout padrão para requisições HTTP em segundos
    /// </summary>
    public int TimeoutSeconds { get; init; } = 30;
}
