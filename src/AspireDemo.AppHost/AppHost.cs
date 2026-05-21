using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var mainEnv = Environment.GetEnvironmentVariable("MAIN_ENV") ?? "dev";

builder.Configuration
    .AddJsonFile($"appsettings.{mainEnv}.json", optional: false, reloadOnChange: true);

var connStr = builder.Configuration[$"{mainEnv}:connstr"]
    ?? throw new InvalidOperationException(
        $"Missing user-secret '{mainEnv}:connstr'. Run: dotnet user-secrets set \"{mainEnv}:connstr\" \"<connection string>\"");

var csb = new SqlConnectionStringBuilder(connStr);
int? hostPort = null;
if (!string.IsNullOrWhiteSpace(csb.DataSource) && csb.DataSource.Contains(','))
{
    var parts = csb.DataSource.Split(',');
    if (parts.Length == 2 && int.TryParse(parts[1], out var p)) hostPort = p;
}

var saPassword = builder.AddParameter($"sql-password-{mainEnv}", csb.Password, secret: true);

var sql = builder
    .AddSqlServer("sql", password: saPassword, port: hostPort)
    .WithImage("mssql/server")
    .WithImageTag("2025-latest")
    .WithDataVolume($"aspire-demo-{mainEnv}-sqldata");

var db = sql.AddDatabase("appdb", databaseName: csb.InitialCatalog);

var api = builder.AddProject<Projects.AspireDemo_Api>("api")
    .WithReference(db)
    .WaitFor(db)
    .WithEnvironment("ConnectionStrings__appdb", connStr)
    .WithEnvironment("MAIN_ENV", mainEnv);

builder.AddNpmApp("mfe", "../mfe", "dev")
    .WithReference(api)
    .WaitFor(api)
    .WithHttpEndpoint(env: "PORT")
    .WithEnvironment("VITE_API_URL", api.GetEndpoint("http"))
    .PublishAsDockerFile();

builder.Build().Run();
