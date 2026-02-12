namespace GitLabMcpServer.Models;

public record ListRepositoryTreeResult(List<GitLabTreeItem>? Tree, string? Error = null) : McpResult(Error);