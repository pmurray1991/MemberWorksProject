using Microsoft.EntityFrameworkCore;
using memberworksAPI.Data;
using memberworksAPI.Models;
namespace memberworksAPI.Routes;

public static class RolesRoutes
{
    public static IEndpointRouteBuilder MapRulesRoutes(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/roles");

        group.MapGet("/", async (AppDbContext db) =>
            await db.Roles.ToListAsync()
        );
        return routes;
    }
    
}