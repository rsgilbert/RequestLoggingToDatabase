using Api.Src.Database;
using Api.Src.Tables;
using Microsoft.EntityFrameworkCore;

namespace Api.Src.Database;

public class RequestLoggingDbContext(DbContextOptions<RequestLoggingDbContext> options) : DbContext(options)
{
    public required DbSet<RequestLog> RequestLogs { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RequestLoggingDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}