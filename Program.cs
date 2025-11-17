using Api.Src.Database;
using Api.Src.Interfaces;
using Api.Src.Middleware;
using Api.Src.Services;
using Microsoft.EntityFrameworkCore;
 
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<IRequestLoggingService, RequestLoggingService>();
builder.Services.AddDbContext<RequestLoggingDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString(nameof(RequestLoggingDbContext)));
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
}

using (var serviceScope = app.Services.CreateScope())
{
    var dbContext = serviceScope.ServiceProvider.GetRequiredService<RequestLoggingDbContext>();
    dbContext.Database.Migrate();
}

app.UseHttpsRedirection();



app.MapGet("/hello", () =>
{
    return "Hello";
})
.WithName("Hello");

app.Run();


