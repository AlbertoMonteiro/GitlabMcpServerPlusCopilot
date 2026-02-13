using GitLabMcpServer.Models;
using Refit;

namespace GitLabMcpServer.Services;

/// <summary>
/// Interface Refit para a API REST do GitLab
/// </summary>
public interface IGitLabApi
{
    /// <summary>
    /// Obtém o conteúdo de um arquivo do repositório
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto (URL-encoded)</param>
    /// <param name="filePath">Caminho do arquivo (URL-encoded)</param>
    /// <param name="ref">Branch, tag ou commit SHA</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    [Get("/api/v4/projects/{projectId}/repository/files/{filePath}")]
    Task<GitLabFileContent> GetFileAsync(
        string projectId,
        string filePath,
        [Query] string @ref,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista arquivos e diretórios em um repositório
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto (URL-encoded)</param>
    /// <param name="ref">Branch, tag ou commit SHA</param>
    /// <param name="path">Caminho do diretório (opcional)</param>
    /// <param name="recursive">Se true, lista recursivamente todos os arquivos</param>
    /// <param name="perPage">Número de itens por página (padrão: 100, máximo: 100)</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    [Get("/api/v4/projects/{projectId}/repository/tree")]
    Task<List<GitLabTreeItem>> GetRepositoryTreeAsync(
        string projectId,
        [Query] string @ref,
        [Query] string? path = null,
        [Query] bool recursive = false,
        [AliasAs("per_page")][Query] int perPage = 100,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista vulnerabilidades de um projeto
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto (URL-encoded)</param>
    /// <param name="state">Filtrar por estado: detected, confirmed, resolved, dismissed, all</param>
    /// <param name="severity">Filtrar por severidade: info, unknown, low, medium, high, critical</param>
    /// <param name="reportType">Filtrar por tipo de relatório: sast, dependency_scanning, container_scanning, dast, etc.</param>
    /// <param name="perPage">Número de itens por página (padrão: 100, máximo: 100)</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    [Get("/api/v4/projects/{projectId}/vulnerabilities")]
    Task<List<GitLabVulnerability>> GetVulnerabilitiesAsync(
        string projectId,
        [Query] string? state = null,
        [Query] string? severity = null,
        [AliasAs("report_type")][Query] string? reportType = null,
        [AliasAs("per_page")][Query] int perPage = 100,
        CancellationToken cancellationToken = default);
}
