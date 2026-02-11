using GitLabMcpServer.Models;
using GitLabMcpServer.Services;
using GitLabMcpServer.Tools;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddUserSecrets<Program>();

builder.Services.Configure<GitLabConfiguration>(builder.Configuration.GetSection("GitLab"));

builder.Services.AddOptionsWithValidateOnStart<GitLabConfiguration>()
    .Validate(config => string.IsNullOrWhiteSpace(config.AccessToken)
            ? throw new InvalidOperationException("GitLab:AccessToken é obrigatório. Configure via appsettings.json ou variável de ambiente GITLAB__ACCESSTOKEN")
            : true);

builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<GitLabConfiguration>>().Value);

builder.Services.AddHttpClient<GitLabService>((sp, client) =>
{
    var config = sp.GetRequiredService<IOptions<GitLabConfiguration>>().Value;
    client.BaseAddress = new Uri(config.BaseUrl);
    client.DefaultRequestHeaders.Add("PRIVATE-TOKEN", config.AccessToken);
    client.Timeout = TimeSpan.FromSeconds(config.TimeoutSeconds);
});

builder.Services.AddSingleton<GitLabService>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithHttpTransport()
    .WithTools<GitLabRepositoryTools>();

var app = builder.Build();
app.MapMcp();

var logger = app.Services.GetRequiredService<ILogger<Program>>();
var config = app.Services.GetRequiredService<IOptions<GitLabConfiguration>>().Value;
logger.LogInformation("🚀 GitLab MCP Server iniciado!");
logger.LogInformation("🔗 GitLab URL: {BaseUrl}", config.BaseUrl);
logger.LogInformation("⏱️  Timeout: {Timeout}s", config.TimeoutSeconds);
logger.LogInformation("📡 Aguardando conexões via stdio...");

await app.RunAsync();