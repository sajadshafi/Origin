var builder = DistributedApplication.CreateBuilder(args);

var dbUsername = builder.AddParameter("db-username", secret: true);
var dbPassword = builder.AddParameter("db-password", secret: true);


var postgres = builder.AddPostgres("postgres", dbUsername, dbPassword)
                      .WithDataVolume(isReadOnly: false)
                      .WithHostPort(54320)
                      .WithPgAdmin();

var originDb = postgres.AddDatabase("origindb");

var originApi = builder.AddProject<Projects.Origin_API>("origin-api")
    .WithReference(originDb)
    .WaitFor(originDb)
    .WithExternalHttpEndpoints();

builder.AddViteApp(name: "origin-ui", appDirectory: "../../src/Origin.UI")
    .WithReference(originApi)
    .WaitFor(originApi)
    .WithEnvironment(context =>
        context.EnvironmentVariables["VITE_API_URL"] =
            ReferenceExpression.Create($"{originApi.GetEndpoint("http")}/api/v1"))
    .WithHttpEndpoint(port: 3000, targetPort: 3000, isProxied: false)
    .WithPnpm(install: true)
    .WithExternalHttpEndpoints(); ;


builder.Build().Run();
