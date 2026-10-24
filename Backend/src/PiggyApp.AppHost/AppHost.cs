using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var jwtPrivateKey = builder.AddParameter("jwt-private-key-pem", secret: true);
var jwtPublicKey = builder.AddParameter("jwt-public-key-pem");
var jwtKeyId = builder.AddParameter("jwt-key-id");
var jwtIssuer = builder.AddParameter("jwt-issuer", secret: true);
var jwtAudience = builder.AddParameter("jwt-audience", secret: true);
var sqlPassword = builder.AddParameter("sql-password", secret: true);
var ocrEndpoint = builder.AddParameter("ocr-endpoint", secret: true);
var ocrApiKey = builder.AddParameter("ocr-api-key", secret: true);

var sql = builder.AddSqlServer("sql", password: sqlPassword, port: 14333)
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);
var identityDb = sql.AddDatabase("piggyapp-identity");
var userProfileDb = sql.AddDatabase("piggyapp-user-profile");
var threadsDb = sql.AddDatabase("piggyapp-threads");
var expensesDb = sql.AddDatabase("piggyapp-expenses");

var mailpit = builder.AddContainer("mailpit", "axllent/mailpit")
    .WithHttpEndpoint(port: 8025, targetPort: 8025, name: "http")
    .WithEndpoint(port: 1025, targetPort: 1025, name: "smtp");

var identityApi = builder.AddProject<PiggyApp_Identity_API>("identity-api")
    .WithHttpsEndpoint(8080, name: "identity-api")
    .WithHttpEndpoint(8081, name: "identity-api-debug")
    .WithReference(identityDb)
    .WaitFor(identityDb)
    .WithEnvironment("Mailpit__Smtp__Host", mailpit.GetEndpoint("smtp").Property(EndpointProperty.Host))
    .WithEnvironment("Mailpit__Smtp__Port", mailpit.GetEndpoint("smtp").Property(EndpointProperty.Port))
    .WithEnvironment("Jwt__PrivateKeyPem", jwtPrivateKey)
    .WithEnvironment("Jwt__PublicKeyPem", jwtPublicKey)
    .WithEnvironment("Jwt__Issuer", jwtIssuer)
    .WithEnvironment("Jwt__Audience", jwtAudience)
    .WithEnvironment("Jwt__KeyId", jwtKeyId)
    .WaitFor(mailpit);

var userProfileApi = builder.AddProject<PiggyApp_UserProfile_API>("user-profile-api")
    .WithHttpsEndpoint(8082, name: "user-profile-api")
    .WithHttpEndpoint(8083, name: "user-profile-api-debug")
    .WithReference(userProfileDb)
    .WithReference(identityApi)
    .WithEnvironment("Jwt__PublicKeyPem", jwtPublicKey)
    .WithEnvironment("Jwt__Issuer", jwtIssuer)
    .WithEnvironment("Jwt__Audience", jwtAudience)
    .WaitFor(userProfileDb)
    .WaitFor(identityApi);

var threadsApi = builder.AddProject<PiggyApp_Threads_API>("threads-api")
    .WithHttpsEndpoint(8084, name: "threads-api")
    .WithHttpEndpoint(8085, name: "threads-api-debug")
    .WithReference(threadsDb)
    .WithReference(identityApi)
    .WithReference(userProfileApi)
    .WithEnvironment("Jwt__PublicKeyPem", jwtPublicKey)
    .WithEnvironment("Jwt__Issuer", jwtIssuer)
    .WithEnvironment("Jwt__Audience", jwtAudience)
    .WaitFor(threadsDb)
    .WaitFor(identityApi)
    .WaitFor(userProfileApi);

var expensesApi = builder.AddProject<Projects.PiggyApp_Expenses_Api>("expenses-api")
    .WithHttpsEndpoint(8086, name: "expenses-api")
    .WithHttpEndpoint(8087, name: "expenses-api-debug")
    .WithReference(expensesDb)
    .WithReference(userProfileApi)
    .WithReference(threadsApi)
    .WithReference(identityApi)
    .WithEnvironment("Ocr__Endpoint", ocrEndpoint)
    .WithEnvironment("Ocr__ApiKey", ocrApiKey)
    .WithEnvironment("Jwt__PublicKeyPem", jwtPublicKey)
    .WithEnvironment("Jwt__Issuer", jwtIssuer)
    .WithEnvironment("Jwt__Audience", jwtAudience)
    .WaitFor(expensesDb)
    .WaitFor(userProfileApi)
    .WaitFor(threadsApi)
    .WaitFor(identityApi);

builder.Build().Run();
