namespace GitLabMcpServer.Models;

public record GetFileContentResult(string? FileContent, string? Error = null) : McpResult(Error);
