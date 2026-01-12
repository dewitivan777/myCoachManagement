using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MyCoachManagement.Core.Interfaces;
using MyCoachManagement.Infrastructure.Data;

namespace MyCoachManagement.Infrastructure.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantService tenantService, ApplicationDbContext dbContext)
    {
        var host = context.Request.Host.Host;
        
        // Extract subdomain (e.g., "acme" from "acme.localhost")
        var parts = host.Split('.');
        string? subdomain = null;
        
        if (parts.Length > 1 && parts[0] != "www")
        {
            subdomain = parts[0];
        }

        if (!string.IsNullOrEmpty(subdomain))
        {
            // Look up tenant by subdomain
            var tenant = await dbContext.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Subdomain == subdomain && t.IsActive);

            if (tenant != null)
            {
                tenantService.SetCurrentTenantId(tenant.Id);
            }
        }

        await _next(context);
    }
}
