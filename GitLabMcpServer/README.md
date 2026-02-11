# GitLab MCP Server

Servidor MCP (Model Context Protocol) em C# para estender as funcionalidades do GitLab, fornecendo acesso à API REST do GitLab através do protocolo MCP.

## 🎯 Objetivo

Este servidor MCP foi criado para suprir as limitações do servidor MCP oficial do GitLab, oferecendo acesso a funcionalidades adicionais da API REST do GitLab que não estão disponíveis no servidor padrão.

## ✨ Funcionalidades

### Ferramentas Disponíveis

1. **GetFileContent** - Obtém o conteúdo de um arquivo do repositório
   - Suporta qualquer branch, tag ou commit SHA
   - Decodifica automaticamente arquivos Base64
   - Retorna o conteúdo completo do arquivo

2. **GetFileMetadata** - Obtém metadados de um arquivo sem baixar o conteúdo
   - Nome e caminho do arquivo
   - Tamanho em bytes
   - Encoding
   - Blob ID e Commit ID
   - Hash SHA256 do conteúdo

## 🚀 Como Usar

### Pré-requisitos

- .NET 9.0 SDK ou superior
- Token de acesso pessoal do GitLab com permissões `read_api` ou `api`

### Configuração

1. **Configure as variáveis de ambiente:**

```bash
# Windows PowerShell
$env:GITLAB_ACCESS_TOKEN="seu-token-aqui"
$env:GITLAB_BASE_URL="https://gitlab.com"  # Opcional, padrão: https://gitlab.com
$env:GITLAB_TIMEOUT_SECONDS="30"           # Opcional, padrão: 30
```

```bash
# Linux/macOS
export GITLAB_ACCESS_TOKEN="seu-token-aqui"
export GITLAB_BASE_URL="https://gitlab.com"  # Opcional
export GITLAB_TIMEOUT_SECONDS="30"           # Opcional
```

2. **Execute o servidor:**

```bash
cd GitLabMcpServer
dotnet run
```

### Configuração no Copilot/Claude

Para usar este servidor MCP como extensor do servidor GitLab padrão, adicione a configuração no seu arquivo de configuração MCP:

**Windows:** `%APPDATA%\Code\User\globalStorage\github.copilot-chat\mcpServers.json`

**Linux/macOS:** `~/.config/Code/User/globalStorage/github.copilot-chat/mcpServers.json`

```json
{
  "mcpServers": {
    "gitlab": {
      "command": "npx",
      "args": ["-y", "@modelcontextprotocol/server-gitlab"]
    },
    "gitlab-extended": {
      "command": "dotnet",
      "args": ["run", "--project", "C:\\caminho\\para\\GitLabMcpServer\\GitLabMcpServer.csproj"],
      "env": {
        "GITLAB_ACCESS_TOKEN": "seu-token-aqui",
        "GITLAB_BASE_URL": "https://gitlab.com"
      }
    }
  }
}
```

## 📝 Exemplos de Uso

### Obter conteúdo de um arquivo

```
Usando a ferramenta GitLab Extended:
- Project ID: "namespace/project-name" ou "123"
- File Path: "src/Program.cs"
- Ref: "main" (branch), "v1.0.0" (tag), ou SHA do commit
```

### Obter metadados de um arquivo

```
Retorna informações sobre o arquivo sem baixar o conteúdo completo:
- Tamanho
- Hash SHA256
- Blob ID
- Commit ID
```

## 🏗️ Arquitetura

O projeto segue boas práticas de desenvolvimento em C#:

- **C# 12+** com features modernas (records, file-scoped namespaces, etc.)
- **.NET 9.0** (LTS)
- **Injeção de Dependências** com Microsoft.Extensions.DependencyInjection
- **Logging estruturado** com Microsoft.Extensions.Logging
- **HttpClient** configurado com factory pattern
- **Tratamento de erros** robusto
- **Documentação XML** em todos os métodos públicos

### Estrutura do Projeto

```
GitLabMcpServer/
├── Models/
│   ├── GitLabConfiguration.cs     # Configuração do servidor
│   └── GitLabFileContent.cs       # DTOs da API do GitLab
├── Services/
│   └── GitLabService.cs           # Cliente da API REST do GitLab
├── Tools/
│   └── GitLabRepositoryTools.cs   # Ferramentas MCP expostas
└── Program.cs                     # Ponto de entrada e configuração
```

## 🔧 Desenvolvimento

### Adicionar Novas Ferramentas

1. Adicione novos métodos na classe `GitLabService` para chamar a API do GitLab
2. Exponha as ferramentas na classe `GitLabRepositoryTools` com os atributos `[McpServerTool]`
3. As ferramentas serão automaticamente registradas e disponibilizadas

### Exemplo de Nova Ferramenta

```csharp
[McpServerTool]
[Description("Descrição da sua ferramenta")]
public async Task<string> MinhaNovaFerramenta(
    [Description("Descrição do parâmetro")] string parametro)
{
    // Implementação
    return resultado;
}
```

## 📚 Referências

- [API REST do GitLab](https://docs.gitlab.com/api/api_resources/)
- [Model Context Protocol](https://modelcontextprotocol.io/)
- [Microsoft Learn - MCP Server](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/build-mcp-server)

## 📄 Licença

Este projeto é fornecido "como está" para uso pessoal e educacional.

## 🤝 Contribuindo

Sinta-se à vontade para abrir issues ou pull requests com melhorias, novas ferramentas ou correções de bugs.
