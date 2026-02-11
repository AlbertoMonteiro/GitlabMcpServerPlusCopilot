using System.ComponentModel;
using GitLabMcpServer.Services;
using ModelContextProtocol.Server;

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
    [McpServerTool]
    [Description("Obtém o conteúdo de um arquivo de um repositório GitLab. " +
                 "Útil para ler código-fonte, configurações ou qualquer arquivo do repositório.")]
    public async Task<string> GetFileContent(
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

            return content;
        }
        catch (Exception ex)
        {
            return $"❌ Erro ao obter arquivo:\n{ex.Message}\n\n" +
                   $"Verifique se:\n" +
                   $"- O projeto '{projectId}' existe e você tem acesso\n" +
                   $"- O arquivo '{filePath}' existe no repositório\n" +
                   $"- A branch/ref '{@ref ?? "main"}' é válida\n" +
                   $"- Seu token de acesso tem as permissões necessárias";
        }
    }

    /// <summary>
    /// Obtém metadados de um arquivo sem baixar todo o conteúdo
    /// </summary>
    /// <param name="projectId">ID ou caminho do projeto</param>
    /// <param name="filePath">Caminho do arquivo</param>
    /// <param name="ref">Branch, tag ou commit SHA</param>
    /// <returns>Informações sobre o arquivo (nome, tamanho, commit, etc.)</returns>
    [McpServerTool]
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
}
