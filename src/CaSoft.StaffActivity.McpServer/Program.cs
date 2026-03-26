using CaSoft.StaffActivity.Application.UseCases;
using CaSoft.StaffActivity.Infrastructure;
using CaSoft.StaffActivity.McpServer.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

// --- Serilog ---
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/mcp-server-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Services.AddSerilog();

// --- Configuration ---
var connectionString = builder.Configuration.GetConnectionString("StaffActivity")
    ?? throw new InvalidOperationException("Connection string 'StaffActivity' is required.");

builder.Services.Configure<McpAuthenticationOptions>(
    builder.Configuration.GetSection(McpAuthenticationOptions.SectionName));

// --- Infrastructure ---
builder.Services.AddInfrastructure(connectionString);

// --- Application Use Cases ---
builder.Services.AddScoped<GetAmbulanciersByWeeklyHoursUseCase>();
builder.Services.AddScoped<GetAmbulanciersByEarliestStartUseCase>();
builder.Services.AddScoped<GetAmbulanciersByAverageStartTimeUseCase>();
builder.Services.AddScoped<GetAmbulancierAverageHoursUseCase>();
builder.Services.AddScoped<GetAmbulanciersByAverageHoursUseCase>();

// --- MCP Server ---
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

await app.RunAsync();
