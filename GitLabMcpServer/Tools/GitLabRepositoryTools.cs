using GitLabMcpServer.Models;
using GitLabMcpServer.Services;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace GitLabMcpServer.Tools;

/// <summary>
/// Ferramentas MCP para interagir com repositórios do GitLab
/// </summary>
[McpServerToolType]
public sealed class GitLabRepositoryTools
{
    private readonly GitLabService _gitLabService;

    public GitLabRepositoryTools(GitLabService gitLabService)
    {
        _gitLabService = gitLabService;
    }

    /// <summary>
    /// Obtém o conteúdo de um arquivo de um repositório GitLab
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto (ex: "namespace/project" ou "123")</param>
    /// <param name="filePath">Caminho completo do arquivo no repositório (ex: "src/Program.cs")</param>
    /// <param name="ref">Branch, tag ou commit SHA. Se não especificado, usa 'main'</param>
    /// <returns>Conteúdo do arquivo como texto</returns>
    [McpServerTool(UseStructuredContent = true)]
    [Description("Obtém o conteúdo de um arquivo de um repositório GitLab. " +
                 "Útil para ler código-fonte, configurações ou qualquer arquivo do repositório.")]
    public async Task<GetFileContentResult> GetFileContent(
        [Description("ID numérico ou caminho completo do projeto (ex: 'namespace/project' ou '123'). " +
                     "Para projetos com namespace, use o formato 'namespace/project-name'")]
        string projectId,

        [Description("Caminho completo do arquivo no repositório, incluindo extensão " +
                     "(ex: 'src/Program.cs', 'README.md', 'package.json')")]
        string filePath,

        [Description("Branch, tag ou commit SHA do qual obter o arquivo. " +
                     "Se não especificado, usa a branch 'main'")]
        string? @ref = null)
    {
        try
        {
            var content = await _gitLabService.GetFileContentAsync(
                projectId, 
                filePath, 
                @ref);

            return new GetFileContentResult(content);
        }
        catch (Exception ex)
        {
            return new GetFileContentResult(null, $"❌ Erro ao obter arquivo:\n{ex.Message}\n\n" +
                   $"Verifique se:\n" +
                   $"- O projeto '{projectId}' existe e você tem acesso\n" +
                   $"- O arquivo '{filePath}' existe no repositório\n" +
                   $"- A branch/ref '{@ref ?? "main"}' é válida\n" +
                   $"- Seu token de acesso tem as permissões necessárias");
        }
    }

    /// <summary>
    /// Obtém metadados de um arquivo sem baixar todo o conteúdo
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto</param>
    /// <param name="filePath">Caminho do arquivo</param>
    /// <param name="ref">Branch, tag ou commit SHA</param>
    /// <returns>Informações sobre o arquivo (nome, tamanho, commit, etc.)</returns>
    [McpServerTool(UseStructuredContent = true)]
    [Description("Obtém informações e metadados de um arquivo do GitLab sem baixar o conteúdo completo. " +
                 "Retorna nome, tamanho, hash, blob ID, commit ID e outras informações.")]
    public async Task<string> GetFileMetadata(
        [Description("ID numérico ou caminho completo do projeto")]
        string projectId,

        [Description("Caminho completo do arquivo no repositório")]
        string filePath,

        [Description("Branch, tag ou commit SHA. Se não especificado, usa 'main'")]
        string? @ref = null)
    {
        try
        {
            var metadata = await _gitLabService.GetFileMetadataAsync(
                projectId, 
                filePath, 
                @ref);

            return $"""
                📄 Arquivo: {metadata.FileName}
                📁 Caminho: {metadata.FilePath}
                📏 Tamanho: {metadata.Size:N0} bytes
                🔤 Encoding: {metadata.Encoding}
                🔖 Ref: {metadata.Ref}
                🆔 Blob ID: {metadata.BlobId}
                💾 Commit ID: {metadata.CommitId}
                🔐 SHA256: {metadata.ContentSha256}
                """;
        }
        catch (Exception ex)
        {
            return $"❌ Erro ao obter metadados do arquivo:\n{ex.Message}";
        }
    }

    /// <summary>
    /// Lista arquivos e diretórios de um repositório GitLab
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto</param>
    /// <param name="path">Caminho do diretório a listar (opcional, vazio = raiz)</param>
    /// <param name="ref">Branch, tag ou commit SHA. Se não especificado, usa 'main'</param>
    /// <param name="recursive">Se true, lista recursivamente todos os arquivos e pastas</param>
    /// <returns>Lista formatada de arquivos e diretórios</returns>
    [McpServerTool(UseStructuredContent = true)]
    [Description("Lista arquivos e diretórios de um repositório GitLab. " +
                 "Permite navegar pela estrutura do repositório, listar o conteúdo de pastas específicas ou obter uma visão completa recursiva.")]
    public async Task<ListRepositoryTreeResult> ListRepositoryTree(
        [Description("ID numérico ou caminho completo do projeto (ex: 'namespace/project' ou '123')")]
        string projectId,

        [Description("Caminho do diretório a listar. Deixe vazio ou use '/' para a raiz do repositório. " +
                     "Exemplos: 'src', 'docs/images', 'lib/utils'")]
        string? path = null,

        [Description("Branch, tag ou commit SHA. Se não especificado, usa 'main'")]
        string? @ref = null,

        [Description("Se true, lista recursivamente todos os arquivos e subdiretórios. " +
                     "Se false, lista apenas o nível atual. Padrão: false")]
        bool recursive = false)
    {
        try
        {
            var tree = await _gitLabService.GetRepositoryTreeAsync(
                projectId,
                path,
                @ref,
                recursive);

            return new ListRepositoryTreeResult(tree);
        }
        catch (Exception ex)
        {
            return new ListRepositoryTreeResult(null, $"❌ Erro ao listar repositório:\n{ex.Message}\n\n" +
                   $"Verifique se:\n" +
                   $"- O projeto '{projectId}' existe e você tem acesso\n" +
                   $"- O caminho '{path ?? "/"}' é válido\n" +
                   $"- A branch/ref '{@ref ?? "main"}' existe\n" +
                   $"- Seu token de acesso tem as permissões necessárias (read_repository)");
        }
    }

    /// <summary>
    /// Lista vulnerabilidades de um projeto GitLab
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto</param>
    /// <param name="state">Filtrar por estado (detected, confirmed, resolved, dismissed, all)</param>
    /// <param name="severity">Filtrar por severidade (info, unknown, low, medium, high, critical)</param>
    /// <param name="reportType">Filtrar por tipo de relatório (sast, dependency_scanning, container_scanning, dast, etc.)</param>
    /// <returns>Lista formatada de vulnerabilidades</returns>
    [McpServerTool(UseStructuredContent = true)]
    [Description("Lista vulnerabilidades detectadas em um projeto GitLab. " +
                 "Permite filtrar por estado (detectada, confirmada, resolvida), severidade (crítica, alta, média, baixa) e tipo de relatório (SAST, dependências, etc.).")]
    public async Task<ListVulnerabilitiesResult> ListVulnerabilities(
        [Description("ID numérico ou caminho completo do projeto (ex: 'namespace/project' ou '123')")]
        string projectId,

        [Description("Filtrar por estado: 'detected' (detectada), 'confirmed' (confirmada), 'resolved' (resolvida), 'dismissed' (descartada), ou deixe vazio para todas")]
        string? state = null,

        [Description("Filtrar por severidade: 'critical', 'high', 'medium', 'low', 'info', 'unknown', ou deixe vazio para todas")]
        string? severity = null,

        [Description("Filtrar por tipo de relatório: 'sast' (análise estática), 'dependency_scanning' (dependências), " +
                     "'container_scanning' (containers), 'dast' (análise dinâmica), 'secret_detection' (segredos), ou deixe vazio para todos")]
        string? reportType = null)
    {
        try
        {
            var vulnerabilities = await _gitLabService.GetVulnerabilitiesAsync(
                projectId,
                state,
                severity,
                reportType);

            return new ListVulnerabilitiesResult(vulnerabilities);
        }
        catch (Exception ex)
        {
            return new ListVulnerabilitiesResult(null, $"❌ Erro ao listar vulnerabilidades:\n{ex.Message}\n\n" +
                   $"Verifique se:\n" +
                   $"- O projeto '{projectId}' existe e você tem acesso\n" +
                   $"- Seu token de acesso tem as permissões necessárias (read_security_resource)\n" +
                   $"- O projeto tem o recurso de segurança habilitado\n" +
                   $"- Existem scans de segurança executados no projeto");
        }
    }
}


