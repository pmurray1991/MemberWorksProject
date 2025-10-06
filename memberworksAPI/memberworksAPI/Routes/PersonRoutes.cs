using Microsoft.EntityFrameworkCore;
using memberworksAPI.Data;
using memberworksAPI.Models;

namespace memberworksAPI.Routes;

public static class PersonRoutes
{
    public static IEndpointRouteBuilder MapPersonRoutes(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/person");

        group.MapGet("/", async (AppDbContext db) =>
            await db.Person.Include(p=> p.PersonRoles)
                .ThenInclude(pr => pr.Role)
                .Select(p => new {
                    p.Id,
                    p.firstName,
                    p.lastName,
                    p.email,
                    p.createdAt,
                    Roles = p.PersonRoles.Select(pr => new
                    {
                        pr.Role.Id,
                        pr.Role.role
                    }).ToList()
                })
                .ToListAsync());

        group.MapGet("/{id}", async (AppDbContext db, int id) =>
        {
            
            var result = await db.Person.Include(p=> p.PersonRoles)
                .ThenInclude(pr => pr.Role)
                .Select(p => new {
                    p.Id,
                    p.firstName,
                    p.lastName,
                    p.email,
                    p.createdAt,
                    Roles = p.PersonRoles.Select(pr => new
                    {
                        pr.Role.Id,
                        pr.Role.role
                    }).ToList()
                }).Where(p => p.Id == id).FirstOrDefaultAsync();
            // var person = await db.Person.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (result == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(result);
        });

        group.MapPut("/{id}", async (AppDbContext db, int id, CreatePersonDto dto) =>
        {
            var person = await db.Person
                .Include(p => p.PersonRoles)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (person is null)
                return Results.NotFound();

            // Update scalar fields
            person.firstName = dto.firstName;
            person.lastName  = dto.lastName;
            person.email     = dto.email;

            // Normalize inputs
            var desiredRoleIds = (dto.roleIds ?? new List<int>()).Distinct().ToHashSet();
            var currentRoleIds = (person.PersonRoles ?? new List<PersonRole>())
                .Select(pr => pr.RoleId)
                .ToHashSet();

            // Determine adds/removes
            var toAdd    = desiredRoleIds.Except(currentRoleIds).ToList();
            var toRemove = currentRoleIds.Except(desiredRoleIds).ToList();

            // Add missing roles
            if (toAdd.Count > 0)
            {
                var newLinks = toAdd.Select(rid => new PersonRole
                {
                    PersonId  = id,
                    RoleId    = rid,
                    createdAt = DateTime.UtcNow
                });
                db.PersonRoles.AddRange(newLinks);
            }

            // Remove old roles
            if (toRemove.Count > 0)
            {
                var linksToRemove = await db.PersonRoles
                    .Where(pr => pr.PersonId == id && toRemove.Contains(pr.RoleId))
                    .ToListAsync();
                db.PersonRoles.RemoveRange(linksToRemove);
            }

            await db.SaveChangesAsync();

            // Return a clean payload
            var result = new
            {
                person.Id,
                person.firstName,
                person.lastName,
                person.email,
                roles = await db.PersonRoles
                    .Where(pr => pr.PersonId == id)
                    .Include(pr => pr.Role)
                    .Select(pr => new { pr.RoleId, name = pr.Role.role })
                    .ToListAsync()
            };

            return Results.Ok(result);
        });

        group.MapDelete("/{id}", async (AppDbContext db, int id) =>
        {
            var person = await db.Person.FirstOrDefaultAsync(p => p.Id == id);
            if (person == null)
            {
                return Results.NotFound();
            }
            db.Person.Remove(person);
            db.PersonRoles.RemoveRange(db.PersonRoles.Where(pr => pr.PersonId == id));
            db.PersonPrograms.RemoveRange(db.PersonPrograms.Where(pp => pp.PersonId == id));
            
            await db.SaveChangesAsync();

            return Results.NoContent();
        });
        
        group.MapPost("/createPerson", async (AppDbContext db, CreatePersonDto dto) =>
        {
            
            var person = new Person
            {
                firstName = dto.firstName,
                lastName = dto.lastName,
                email = dto.email
            };

            db.Person.Add(person);
            await db.SaveChangesAsync(); // Get the generated Id

            // Create PersonRole link entries
            foreach (var roleId in dto.roleIds)
            {
                db.PersonRoles.Add(new PersonRole
                {
                    PersonId = person.Id,
                    RoleId = roleId,
                    createdAt = DateTime.UtcNow
                });
            }

            await db.SaveChangesAsync();

            return Results.Created($"/api/person/{person.Id}", new { person.Id });
        });

        return routes;
    }
}