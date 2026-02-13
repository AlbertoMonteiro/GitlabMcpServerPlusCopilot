# GitLab MCP Server

A Model Context Protocol (MCP) server written in C# to extend GitLab functionality, providing access to GitLab's REST API through the MCP protocol.

## 🎯 Purpose

This MCP server was created to address the limitations of the official GitLab MCP server, offering access to additional GitLab REST API features that are not available in the standard server.

## ✨ Features

### Available Tools

1. **GetFileContent** - Retrieves file content from a repository
   - Supports any branch, tag, or commit SHA
   - Automatically decodes Base64 files
   - Returns complete file content

2. **GetFileMetadata** - Retrieves file metadata without downloading content
   - File name and path
   - Size in bytes
   - Encoding
   - Blob ID and Commit ID
   - Content SHA256 hash

3. **ListRepositoryTree** - Lists files and directories in a repository
   - Navigate through repository structure
   - List contents of specific folders
   - Recursive listing support
   - Organized output with directories and files separated

4. **ListVulnerabilities** - Lists vulnerabilities detected in a project
   - Filter by state (detected, confirmed, resolved, dismissed)
   - Filter by severity (critical, high, medium, low, info, unknown)
   - Filter by report type (SAST, dependency scanning, container scanning, DAST, secret detection)
   - Supports GitLab Security features

## 🚀 Getting Started

### Prerequisites

- .NET 10 SDK or higher
- GitLab Personal Access Token with `read_api` or `api` permissions
- For vulnerabilities: `read_security_resource` permission

### Configuration

The server uses the modern .NET configuration system with `appsettings.json` and user secrets.

1. **Configure using User Secrets (recommended for development):**

```bash
cd GitLabMcpServer
dotnet user-secrets set "GitLab:AccessToken" "your-token-here"
dotnet user-secrets set "GitLab:BaseUrl" "https://gitlab.com"
dotnet user-secrets set "GitLab:TimeoutSeconds" "30"
```

2. **Or configure using `appsettings.json`:**

```json
{
  "GitLab": {
    "BaseUrl": "https://gitlab.com",
    "AccessToken": "your-token-here",
    "TimeoutSeconds": 30
  }
}
```

3. **Or use environment variables:**

The server supports environment variables using the standard .NET configuration pattern:

```bash
# Windows PowerShell
$env:GITLAB__BASEURL="https://gitlab.com"
$env:GITLAB__ACCESSTOKEN="your-token-here"
$env:GITLAB__TIMEOUTSECONDS="30"
```

```bash
# Linux/macOS
export GITLAB__BASEURL="https://gitlab.com"
export GITLAB__ACCESSTOKEN="your-token-here"
export GITLAB__TIMEOUTSECONDS="30"
```

> **Note:** Environment variables use double underscores (`__`) to represent nested configuration sections.

4. **Run the server:**

```bash
cd GitLabMcpServer
dotnet run
```

### GitHub Copilot Configuration

To use this MCP server as an extension to the standard GitLab server, add the configuration to your MCP configuration file:

**Windows:** `%APPDATA%\Code\User\globalStorage\github.copilot-chat\mcpServers.json`

**Linux/macOS:** `~/.config/Code/User/globalStorage/github.copilot-chat/mcpServers.json`

```json
{
  "mcpServers": {
    "gitlab": {
      "command": "npx",
      "args": ["-y", "@modelcontextprotocol/server-gitlab"]
    },
    "gitlab-plus": {
      "command": "dotnet",
      "args": ["run", "--project", "C:\\path\\to\\GitLabMcpServer\\GitLabMcpServer.csproj"],
      "env": {
        "GITLAB__ACCESSTOKEN": "your-token-here",
        "GITLAB__BASEURL": "https://gitlab.com",
        "GITLAB__TIMEOUTSECONDS": "30"
      }
    }
  }
}
```

## 📝 Usage Examples

### Get File Content

```
Using GitLab Plus tool:
- Project ID: "namespace/project-name" or "123"
- File Path: "src/Program.cs"
- Ref: "main" (branch), "v1.0.0" (tag), or commit SHA
```

### Get File Metadata

```
Returns file information without downloading complete content:
- Size
- SHA256 hash
- Blob ID
- Commit ID
```

### List Repository Tree

```
Navigate repository structure:
- List root: ListRepositoryTree("namespace/project")
- List specific folder: ListRepositoryTree("namespace/project", "src")
- Recursive listing: ListRepositoryTree("namespace/project", recursive: true)
- Specific branch: ListRepositoryTree("namespace/project", ref: "develop")
```

### List Vulnerabilities

```
Security scanning results:
- All vulnerabilities: ListVulnerabilities("namespace/project")
- Critical detected: ListVulnerabilities("namespace/project", state: "detected", severity: "critical")
- Dependency issues: ListVulnerabilities("namespace/project", reportType: "dependency_scanning")
```

## 🏗️ Architecture

The project follows modern C# development best practices:

- **C# 14** with modern features (records, file-scoped namespaces, primary constructors, etc.)
- **.NET 10**
- **Dependency Injection** with Microsoft.Extensions.DependencyInjection
- **Structured Logging** with Microsoft.Extensions.Logging
- **Refit** for typed HTTP clients
- **IConfiguration** and Options Pattern for configuration
- **Robust error handling**
- **XML documentation** on all public methods

### Project Structure

```
GitLabMcpServer/
├── Models/
│   ├── GitLabConfiguration.cs        # Server configuration
│   ├── GitLabFileContent.cs          # GitLab API DTOs
│   ├── GitLabTreeItem.cs             # Repository tree items
│   ├── GitLabVulnerability.cs        # Security vulnerabilities
│   ├── GetFileContentResult.cs       # Tool results
│   ├── ListRepositoryTreeResult.cs   # Tool results
│   └── ListVulnerabilitiesResult.cs  # Tool results
├── Services/
│   ├── IGitLabApi.cs                 # Refit interface for GitLab API
│   └── GitLabService.cs              # GitLab REST API client
├── Tools/
│   └── GitLabRepositoryTools.cs      # MCP tools exposed
├── appsettings.json                  # Default configuration
└── Program.cs                        # Entry point and configuration
```

## 🔧 Development

### Adding New Tools

1. Add a new endpoint to `IGitLabApi` interface with Refit attributes
2. Add corresponding method in `GitLabService` to call the API
3. Expose the tool in `GitLabRepositoryTools` class with `[McpServerTool]` attribute
4. Tools will be automatically registered and made available

### Example of a New Tool

```csharp
[McpServerTool(UseStructuredContent = true)]
[Description("Your tool description")]
public async Task<YourResult> YourNewTool(
    [Description("Parameter description")] string parameter)
{
    try
    {
        var result = await _gitLabService.YourMethodAsync(parameter);
        return new YourResult(result);
    }
    catch (Exception ex)
    {
        return new YourResult(null, $"❌ Error: {ex.Message}");
    }
}
```

## 📚 References

- [GitLab REST API](https://docs.gitlab.com/api/api_resources/)
- [Model Context Protocol](https://modelcontextprotocol.io/)
- [Microsoft Learn - MCP Server](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/build-mcp-server)
- [Refit - The automatic type-safe REST library](https://github.com/reactiveui/refit)

## 📄 License

This project is licensed under the MIT License.

## 🤝 Contributing

Feel free to open issues or pull requests with improvements, new tools, or bug fixes.
