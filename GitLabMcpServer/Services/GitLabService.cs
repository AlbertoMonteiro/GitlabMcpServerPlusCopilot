using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GitLabMcpServer.Models;
using Microsoft.Extensions.Logging;

namespace GitLabMcpServer.Services;

/// <summary>
/// Serviço para interagir com a API REST do GitLab
/// </summary>
public sealed class GitLabService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GitLabService> _logger;
    private readonly GitLabConfiguration _configuration;

    public GitLabService(
        HttpClient httpClient,
        GitLabConfiguration configuration,
        ILogger<GitLabService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;

        ConfigureHttpClient();
    }

    /// <summary>
    /// Configura o HttpClient com as configurações necessárias
    /// </summary>
    private void ConfigureHttpClient()
    {
        _httpClient.BaseAddress = new Uri(_configuration.BaseUrl);
        _httpClient.DefaultRequestHeaders.Add("PRIVATE-TOKEN", _configuration.AccessToken);
        _httpClient.Timeout = TimeSpan.FromSeconds(_configuration.TimeoutSeconds);
        _logger.LogInformation("GitLab Service configurado para: {BaseUrl}", _configuration.BaseUrl);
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
            // URL-encode do project ID e file path
            var encodedProjectId = Uri.EscapeDataString(projectId);
            var encodedFilePath = Uri.EscapeDataString(filePath);
            var refParam = string.IsNullOrWhiteSpace(@ref) ? "main" : @ref;

            var url = $"/api/v4/projects/{encodedProjectId}/repository/files/{encodedFilePath}?ref={Uri.EscapeDataString(refParam)}";

            _logger.LogInformation("Buscando arquivo: {FilePath} do projeto: {ProjectId} ref: {Ref}", 
                filePath, projectId, refParam);

            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var fileContent = await response.Content.ReadFromJsonAsync<GitLabFileContent>(
                cancellationToken: cancellationToken);

            if (fileContent?.Content is null)
            {
                throw new InvalidOperationException($"Conteúdo do arquivo '{filePath}' está vazio ou nulo");
            }

            // Decodificar o conteúdo (GitLab retorna em Base64 por padrão)
            var decodedContent = fileContent.Encoding?.ToLowerInvariant() == "base64"
                ? DecodeBase64(fileContent.Content)
                : fileContent.Content;

            _logger.LogInformation("Arquivo obtido com sucesso: {FilePath} ({Size} bytes)", 
                filePath, fileContent.Size);

            return decodedContent;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Erro HTTP ao buscar arquivo: {FilePath}", filePath);
            throw new InvalidOperationException(
                $"Erro ao buscar arquivo '{filePath}': {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado ao buscar arquivo: {FilePath}", filePath);
            throw;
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

            var url = $"/api/v4/projects/{encodedProjectId}/repository/files/{encodedFilePath}?ref={Uri.EscapeDataString(refParam)}";

            _logger.LogInformation("Buscando metadados do arquivo: {FilePath}", filePath);

            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var fileContent = await response.Content.ReadFromJsonAsync<GitLabFileContent>(
                cancellationToken: cancellationToken);

            if (fileContent is null)
            {
                throw new InvalidOperationException($"Não foi possível obter metadados do arquivo '{filePath}'");
            }

            return fileContent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar metadados do arquivo: {FilePath}", filePath);
            throw;
        }
    }
}
