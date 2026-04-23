using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

var nacosAuthEnabled = builder.Configuration["Nacos:AuthEnabled"] ?? "false";
var nacosAuthToken = builder.Configuration["Nacos:AuthToken"]
    ?? "VGhpc0lzTXlDdXN0b21TZWNyZXRLZXkwMTIzNDU2Nzg5MDEyMzQ1Njc4OTAxMjM0NTY3ODkwMTI=";
var nacosUsername = builder.Configuration["Nacos:Username"]
    ?? (bool.TryParse(nacosAuthEnabled, out var authEnabled) && authEnabled ? "nacos" : string.Empty);
var nacosPassword = builder.Configuration["Nacos:Password"]
    ?? (bool.TryParse(nacosAuthEnabled, out authEnabled) && authEnabled ? "nacos" : string.Empty);
var nacosNamespace = builder.Configuration["Nacos:Namespace"] ?? string.Empty;

var nacos = builder.AddContainer("nacos", "nacos/nacos-server", "v3.1.1")
    .WithEnvironment("MODE", "standalone")
    .WithEnvironment("SPRING_DATASOURCE_PLATFORM", string.Empty)
    .WithEnvironment("NACOS_AUTH_ENABLE", nacosAuthEnabled)
    .WithEnvironment("NACOS_AUTH_TOKEN", nacosAuthToken)
    .WithEnvironment("NACOS_AUTH_IDENTITY_KEY", "serverIdentity")
    .WithEnvironment("NACOS_AUTH_IDENTITY_VALUE", "security")
    .WithEnvironment("JVM_XMS", builder.Configuration["Nacos:JVM:Xms"] ?? "512m")
    .WithEnvironment("JVM_XMX", builder.Configuration["Nacos:JVM:Xmx"] ?? "512m")
    .WithEnvironment("JVM_XMN", builder.Configuration["Nacos:JVM:Xmn"] ?? "256m")
    .WithHttpEndpoint(name: "console", port: 8080, targetPort: 8080, isProxied: false)
    .WithHttpEndpoint(name: "http", port: 8848, targetPort: 8848, isProxied: false)
    .WithHttpHealthCheck("/nacos", endpointName: "http");

builder.AddProject<Projects.RedNb_Nacos_Sample_WebApi>("sample-webapi")
    .WaitFor(nacos)
    .WithEnvironment("Nacos__ServerAddresses", nacos.GetEndpoint("http").Property(EndpointProperty.HostAndPort))
    .WithEnvironment("Nacos__Username", nacosUsername)
    .WithEnvironment("Nacos__Password", nacosPassword)
    .WithEnvironment("Nacos__Namespace", nacosNamespace)
    .WithEnvironment("Nacos__EnableGrpc", "false");

builder.AddProject<Projects.RedNb_Nacos_Sample_Console>("sample-console")
    .WaitFor(nacos)
    .WithEnvironment("Nacos__ServerAddresses", nacos.GetEndpoint("http").Property(EndpointProperty.HostAndPort))
    .WithEnvironment("Nacos__Username", nacosUsername)
    .WithEnvironment("Nacos__Password", nacosPassword)
    .WithEnvironment("Nacos__Namespace", nacosNamespace)
    .WithEnvironment("Nacos__EnableGrpc", "false");

builder.Build().Run();
