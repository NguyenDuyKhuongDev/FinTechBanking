var builder = DistributedApplication.CreateBuilder(args);
var postgres = builder.AddPostgres("postgres")
    .WithImageTag("latest")
    .WithVolume("corebanking-db","/var/lib/postgresql")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin(rbuilder=> { 
    rbuilder.WithImageTag("latest");});

var corebankingDb = postgres.AddDatabase("corebanking-db","corebanking");

builder.AddProject<Projects.CoreBankingApi>("corebankingapi")
    .WithReference(corebankingDb).WaitFor(postgres);

builder.AddProject<Projects.CoreBanking_MigrationService>("corebanking-migrationservice");

builder.Build().Run();
