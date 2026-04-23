using RedNb.Nacos.AspNetCore.Configuration;
using RedNb.Nacos.AspNetCore.HealthChecks;
using RedNb.Nacos.AspNetCore.ServiceRegistry;
using RedNb.Nacos.Core;
using RedNb.Nacos.Core.Naming;
using RedNb.Nacos.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
var nacosServerAddresses = builder.Configuration["Nacos:ServerAddresses"] ?? "localhost:8848";
var nacosUsername = builder.Configuration["Nacos:Username"] ?? "nacos";
var nacosPassword = builder.Configuration["Nacos:Password"] ?? "nacos";
var nacosNamespace = builder.Configuration["Nacos:Namespace"] ?? string.Empty;
var nacosEnableGrpc = bool.TryParse(builder.Configuration["Nacos:EnableGrpc"], out var enableGrpc) && enableGrpc;

// Add Nacos configuration as a source
builder.Configuration.AddNacosConfiguration(source =>
{
    source.Options.ServerAddresses = nacosServerAddresses;
    source.Options.Username = nacosUsername;
    source.Options.Password = nacosPassword;
    source.Options.Namespace = nacosNamespace;
    source.Options.EnableGrpc = nacosEnableGrpc;
    source.ConfigItems.Add(new NacosConfigurationItem { DataId = "app-config", Group = "DEFAULT_GROUP", Optional = true });
    source.ConfigItems.Add(new NacosConfigurationItem { DataId = "db-config", Group = "DEFAULT_GROUP", Optional = true });
});

// Add Nacos services using DI extensions
builder.Services.AddNacos(options =>
{
    options.ServerAddresses = nacosServerAddresses;
    options.Username = nacosUsername;
    options.Password = nacosPassword;
    options.Namespace = nacosNamespace;
    options.EnableGrpc = nacosEnableGrpc;
    options.DefaultTimeout = 5000;
});

// Add Nacos health checks
builder.Services.AddHealthChecks()
    .AddNacos();

// Add controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

// Map health check endpoint
app.MapHealthChecks("/health");

// Use Nacos service registry for automatic registration
app.UseNacosServiceRegistry(
    serviceName: "sample-webapi",
    port: 5000,
    metadata: new Dictionary<string, string>
    {
        { "version", "1.0.0" },
        { "env", app.Environment.EnvironmentName }
    });

app.Run();
