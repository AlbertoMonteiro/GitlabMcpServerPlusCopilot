using System.Text;
using GitLabMcpServer.Models;
using Microsoft.Extensions.Logging;

namespace GitLabMcpServer.Services;

/// <summary>
/// Serviço para interagir com a API REST do GitLab
/// </summary>
public sealed class GitLabService
{
    private readonly IGitLabApi _gitLabApi;
    private readonly ILogger<GitLabService> _logger;

    public GitLabService(
        IGitLabApi gitLabApi,
        ILogger<GitLabService> logger)
    {
        _gitLabApi = gitLabApi;
        _logger = logger;
    }

    /// <summary>
    /// Obtém o conteúdo de um arquivo do repositório GitLab
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto (URL-encoded)</param>
    /// <param name="filePath">Caminho do arquivo no repositório</param>
    /// <param name="ref">Branch, tag ou commit SHA (padrão: main)</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Conteúdo do arquivo decodificado</returns>
    public async Task<string> GetFileContentAsync(
        string projectId,
        string filePath,
        string? @ref = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var encodedProjectId = Uri.EscapeDataString(projectId);
            var encodedFilePath = Uri.EscapeDataString(filePath);
            var refParam = string.IsNullOrWhiteSpace(@ref) ? "main" : @ref;

            _logger.LogInformation("Buscando arquivo: {FilePath} do projeto: {ProjectId} ref: {Ref}", 
                filePath, projectId, refParam);

            var fileContent = await _gitLabApi.GetFileAsync(
                encodedProjectId,
                encodedFilePath,
                refParam,
                cancellationToken);

            if (fileContent?.Content is null)
            {
                throw new InvalidOperationException($"Conteúdo do arquivo '{filePath}' está vazio ou nulo");
            }

            var decodedContent = fileContent.Encoding?.ToLowerInvariant() == "base64"
                ? DecodeBase64(fileContent.Content)
                : fileContent.Content;

            _logger.LogInformation("Arquivo obtido com sucesso: {FilePath} ({Size} bytes)", 
                filePath, fileContent.Size);

            return decodedContent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar arquivo: {FilePath}", filePath);
            throw new InvalidOperationException(
                $"Erro ao buscar arquivo '{filePath}': {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Decodifica uma string Base64
    /// </summary>
    private static string DecodeBase64(string base64Content)
    {
        var bytes = Convert.FromBase64String(base64Content);
        return Encoding.UTF8.GetString(bytes);
    }

    /// <summary>
    /// Obtém metadados do arquivo sem decodificar o conteúdo
    /// </summary>
    public async Task<GitLabFileContent> GetFileMetadataAsync(
        string projectId,
        string filePath,
        string? @ref = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var encodedProjectId = Uri.EscapeDataString(projectId);
            var encodedFilePath = Uri.EscapeDataString(filePath);
            var refParam = string.IsNullOrWhiteSpace(@ref) ? "main" : @ref;

            _logger.LogInformation("Buscando metadados do arquivo: {FilePath}", filePath);

            var fileContent = await _gitLabApi.GetFileAsync(
                encodedProjectId,
                encodedFilePath,
                refParam,
                cancellationToken);

            return fileContent ?? throw new InvalidOperationException($"Não foi possível obter metadados do arquivo '{filePath}'");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar metadados do arquivo: {FilePath}", filePath);
            throw;
        }
    }

    /// <summary>
    /// Lista arquivos e diretórios em um repositório
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto</param>
    /// <param name="path">Caminho do diretório (opcional, vazio = raiz)</param>
    /// <param name="ref">Branch, tag ou commit SHA (padrão: main)</param>
    /// <param name="recursive">Se true, lista recursivamente todos os arquivos</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Lista de arquivos e diretórios</returns>
    public async Task<List<GitLabTreeItem>> GetRepositoryTreeAsync(
        string projectId,
        string? path = null,
        string? @ref = null,
        bool recursive = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var encodedProjectId = Uri.EscapeDataString(projectId);
            var refParam = string.IsNullOrWhiteSpace(@ref) ? "main" : @ref;

            _logger.LogInformation("Listando árvore do repositório: {ProjectId}, path: {Path}, ref: {Ref}, recursive: {Recursive}",
                projectId, path ?? "/", refParam, recursive);

            var tree = await _gitLabApi.GetRepositoryTreeAsync(
                encodedProjectId,
                refParam,
                path,
                recursive,
                100,
                cancellationToken);

            _logger.LogInformation("Árvore obtida com sucesso: {Count} itens encontrados", tree.Count);

            return tree;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar árvore do repositório: {ProjectId}", projectId);
            throw new InvalidOperationException(
                $"Erro ao listar árvore do repositório '{projectId}': {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Lista vulnerabilidades de um projeto
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto</param>
    /// <param name="state">Filtrar por estado (detected, confirmed, resolved, dismissed, all)</param>
    /// <param name="severity">Filtrar por severidade (info, unknown, low, medium, high, critical)</param>
    /// <param name="reportType">Filtrar por tipo de relatório (sast, dependency_scanning, etc.)</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Lista de vulnerabilidades</returns>
    public async Task<List<GitLabVulnerability>> GetVulnerabilitiesAsync(
        string projectId,
        string? state = null,
        string? severity = null,
        string? reportType = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var encodedProjectId = Uri.EscapeDataString(projectId);

            _logger.LogInformation("Listando vulnerabilidades do projeto: {ProjectId}, state: {State}, severity: {Severity}, reportType: {ReportType}",
                projectId, state ?? "all", severity ?? "all", reportType ?? "all");

            var vulnerabilities = await _gitLabApi.GetVulnerabilitiesAsync(
                encodedProjectId,
                state,
                severity,
                reportType,
                100,
                cancellationToken);

            _logger.LogInformation("Vulnerabilidades obtidas com sucesso: {Count} encontradas", vulnerabilities.Count);

            return vulnerabilities;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar vulnerabilidades do projeto: {ProjectId}", projectId);
            throw new InvalidOperationException(
                $"Erro ao listar vulnerabilidades do projeto '{projectId}': {ex.Message}", ex);
        }
    }
}


