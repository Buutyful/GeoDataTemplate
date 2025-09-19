using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Infra
builder.AddNpgsqlDbContext<AppDbContext>("db", configureDbContextOptions: options =>
{
    options.UseNpgsql(o => o.UseNetTopologySuite());
});

var app = builder.Build();

// ENABLE THE POSTGIS EXTENSION ON THE DB
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var strategy = dbContext.Database.CreateExecutionStrategy();
    try
    {
        await strategy.ExecuteAsync(async () =>
        {
            await dbContext.EnsurePostgis();
            await dbContext.Database.MigrateAsync();
        });
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}


app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();



public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<City> Cities => Set<City>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<City>().Property(b => b.Location).HasColumnType("geography (point)");
        base.OnModelCreating(builder);
    }
    //This method is to be used to enable postgis on db
    public async Task EnsurePostgis()
    {
        await Database.ExecuteSqlRawAsync("CREATE EXTENSION IF NOT EXISTS postgis");
    }
}

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Point Location { get; set; } = new Point(10, 10);
}