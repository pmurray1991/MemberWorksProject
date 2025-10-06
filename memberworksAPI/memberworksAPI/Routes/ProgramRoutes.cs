using Microsoft.EntityFrameworkCore;
using memberworksAPI.Data;
using memberworksAPI.Models;
namespace memberworksAPI.Routes;

public static class ProgramRoutes
{
    public static IEndpointRouteBuilder MapProgramRoutes(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/program");

        group.MapGet("/", async (AppDbContext db) =>
            await db.Programs
                .Include(p=> p.PersonPrograms)
                .ThenInclude(pp=> pp.Person)
                .Select(p  => new
                {
                    p.Id,
                    p.name,
                    p.description,
                    p.startDate,
                    p.endDate,
                    personPrograms = p.PersonPrograms.Select(pp => new
                    {
                        pp.PersonId,
                    }).ToList()
                } ).ToListAsync());

        group.MapGet("/{id}", async (AppDbContext db, int id) =>
        {
            var program = await db.Programs.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (program == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(program);
        });

        group.MapPost("/createProgram", async (AppDbContext db, Programs program) =>
        {
            db.Programs.Add(program);
            await db.SaveChangesAsync();
            return Results.Created($"/api/Program/{program.Id}", program);
        });

        group.MapPost("/{programId}/people", async (AppDbContext db, int programId, AssignPeopleDto dto) =>
        {
            var program = await db.Programs
                .Include(p => p.PersonPrograms)
                .FirstOrDefaultAsync(p => p.Id == programId);

            if (program == null)
                return Results.NotFound();

            var personIds = (dto.personIds ?? new List<int>()).Distinct().ToHashSet();
            var currentPersonIds = (program.PersonPrograms ?? new List<PersonProgram>())
                .Select(pp => pp.PersonId)
                .ToHashSet();

            var toAdd = personIds.Except(currentPersonIds).ToList();
            var toRemove = currentPersonIds.Except(personIds).ToList();

            if (toAdd.Count > 0)
            {
                var newLinks = toAdd.Select(pid => new PersonProgram
                {
                    PersonId = pid,
                    ProgramId = programId,
                    createdAt = DateTime.UtcNow
                });
                db.PersonPrograms.AddRange(newLinks);
            }

            if (toRemove.Count > 0)
            {
                var linksToRemove = await db.PersonPrograms
                    .Where(pp => pp.ProgramId == programId && toRemove.Contains(pp.PersonId))
                    .ToListAsync();
                db.PersonPrograms.RemoveRange(linksToRemove);
            }

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapPut("/{id}", async (AppDbContext db, int id, Programs program) =>
        {
            var programToUpdate = await db.Programs.FirstOrDefaultAsync(p => p.Id == id);
            if (programToUpdate == null)
            {
                return Results.NotFound();
            }

            programToUpdate.name = program.name;
            programToUpdate.description = program.description;
            programToUpdate.startDate = program.startDate;
            programToUpdate.endDate = program.endDate;
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id}", async (AppDbContext db, int id) =>
        {
            var program = await db.Programs.FirstOrDefaultAsync(p => p.Id == id);
            if (program == null)
            {
                return Results.NotFound();
            }

            db.Programs.Remove(program);
            db.PersonPrograms.RemoveRange(db.PersonPrograms.Where(pp => pp.ProgramId == id));
            await db.SaveChangesAsync();
            
            return Results.NoContent();
        });
        

        return routes;
    }
    
    
}