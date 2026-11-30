// DocumentService.Api/Health/DatabaseHealthCheck.cs
using DocumentService.DataAccess.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DocumentService.Api.Health;

public sealed class DatabaseHealthCheck(DocumentDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
    {
        return await db.Database.CanConnectAsync(ct)
            ? HealthCheckResult.Healthy("PostgreSQL reachable")
            : HealthCheckResult.Unhealthy("PostgreSQL unreachable");
    }
}