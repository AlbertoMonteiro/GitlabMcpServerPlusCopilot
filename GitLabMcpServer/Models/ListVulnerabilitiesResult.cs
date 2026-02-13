namespace GitLabMcpServer.Models;

public record ListVulnerabilitiesResult(List<GitLabVulnerability>? Vulnerabilities, string? Error = null) : McpResult(Error);