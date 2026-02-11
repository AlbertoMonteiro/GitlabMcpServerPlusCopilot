# Como Configurar o GitLab MCP Server

## 🔧 Configuração Rápida para VS Code

### 1. Definir Variáveis de Ambiente

**No Windows (PowerShell):**
```powershell
$env:GITLAB_ACCESS_TOKEN="seu-token-aqui"
$env:GITLAB_BASE_URL="https://gitlab.com"  # Opcional
```

**No Linux/macOS:  
```bash
export GITLAB_ACCESS_TOKEN="seu-token-aqui"
export GITLAB_BASE_URL="https://gitlab.com"  # Opcional
```

### 2. Adicionar ao arquivo de configuração MCP

Crie ou edite o arquivo de configuração MCP do GitHub Copilot:

**Windows:** `%APPDATA%\Code\User\globalStorage\github.copilot-chat\mcpServers.json`  
**Linux/macOS:** `~/.config/Code/User/globalStorage/github.copilot-chat/mcpServers.json`

Adicione a seguinte configuração:

```json
{
  "mcpServers": {
    "gitlab": {
      "command": "npx",
      "args": ["-y", "@modelcontextprotocol/server-gitlab"]
    },
    "gitlab-extended": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "C:\\caminho\\completo\\para\\GitLabMcpServer.csproj"
      ],
      "env": {
        "GITLAB_ACCESS_TOKEN": "seu-token-aqui",
        "GITLAB_BASE_URL": "https://gitlab.com"
      }
    }
  }
}
```

**⚠️ Importante:** Substitua `C:\\caminho\\completo\\para\\GitLabMcpServer.csproj` pelo caminho completo real do seu projeto.

### 3. Obter Token de Acesso do GitLab

1. Acesse GitLab > Settings > Access Tokens
2. Crie um novo token com as permissões:
   - `read_api` (recomendado) OU
   - `api` (mais permissões)
3. Copie o token gerado (ele só será exibido uma vez)

## 📝 Exemplo de Uso

Depois de configurado, você pode usar as ferramentas no GitHub Copilot:

```
Obter o conteúdo do arquivo README.md do projeto namespace/project-name
```

```
Obter metadados do arquivo src/Program.cs da branch develop do projeto 123
```

## 🛠️ Ferramentas Disponíveis

### GetFileContent
Obtém o conteúdo completo de um arquivo do repositório.

**Parâmetros:**
- `projectId`: ID numérico ou caminho do projeto (ex: "namespace/project" ou "123")
- `filePath`: Caminho completo do arquivo (ex: "src/Program.cs")
- `ref`: Branch, tag ou commit SHA (opcional, padrão: "main")

### GetFileMetadata
Obtém metadados de um arquivo sem baixar o conteúdo.

**Parâmetros:**
- `projectId`: ID numérico ou caminho do projeto
- `filePath`: Caminho completo do arquivo
- `ref`: Branch, tag ou commit SHA (opcional, padrão: "main")

**Retorna:**
- Nome do arquivo
- Tamanho em bytes
- Encoding
- Blob ID
- Commit ID
- Hash SHA256

## 🔒 Segurança

- **Nunca** commite arquivos `.env` ou configurações com tokens reais
- Use tokens com as permissões mínimas necessárias
- Para ambientes de produção, considere usar secrets managers
- Revogue tokens quando não forem mais necessários

## 🐛 Solução de Problemas

### Erro: "GITLAB_ACCESS_TOKEN é obrigatória"
Verifique se você definiu a variável de ambiente corretamente.

### Erro: "Arquivo não encontrado"
- Verifique se o `projectId` está correto
- Confirme que o `filePath` existe no repositório
- Verifique se a `ref` (branch/tag) está correta
- Certifique-se de que seu token tem permissões de leitura

### Servidor não inicia
- Verifique se o caminho para o `.csproj` está correto
- Confirme que o .NET 9.0 SDK está instalado: `dotnet --version`
- Verifique os logs do servidor no console

## 📚 Recursos Adicionais

- [Documentação da API GitLab](https://docs.gitlab.com/api/repository_files/)
- [Model Context Protocol](https://modelcontextprotocol.io/)
- [GitHub Copilot](https://github.com/features/copilot)
