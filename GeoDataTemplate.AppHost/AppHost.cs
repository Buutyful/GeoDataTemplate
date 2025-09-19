var builder = DistributedApplication.CreateBuilder(args);


var posgre = builder.AddPostgres("postgre")
    .WithImage("postgis/postgis")
    .WithImageTag("latest")
    .WithPgAdmin()
    .WithDataVolume();

var db = posgre.AddDatabase("db");

builder.AddProject<Projects.GeoDataTemplate_Api>("geodatatemplate-api")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
