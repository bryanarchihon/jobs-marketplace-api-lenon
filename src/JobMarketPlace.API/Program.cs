using JobMarketPlace.API;
using JobMarketPlace.API.Authentication;
using JobMarketPlace.API.Middleware;
using JobMarketPlace.API.Swagger;
using JobMarketPlace.Application;
using JobMarketPlace.Infrastructure;
using JobMarketPlace.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("X-Api-Key", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Name = "X-Api-Key",
        Description = "API key required for authenticated endpoints"
    });

    options.OperationFilter<ApiKeyOperationFilter>();
});

var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

builder.Services.AddPresentation(configuration)
                .AddApplication(configuration)
                .AddInfrastructure(configuration);

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
    await seeder.SeedAsync();
}

// Seed API users into the in-memory user store

var userStore = app.Services.GetRequiredService<InMemoryUserStore>();

userStore.RegisterUser(new ApiUser
{
    CustomerId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
    Name = "Admin User",
    ApiKey = "admin-api-key-001",
    Role = RoleEnum.Admin
});

userStore.RegisterUser(new ApiUser
{
    CustomerId = Guid.Parse("00000000-0000-0000-0000-000000000002"),
    Name = "Basic User",
    ApiKey = "basic-api-key-001",
    Role = RoleEnum.Basic
});

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<AuthenticationMiddleware>();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
