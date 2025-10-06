using Microsoft.EntityFrameworkCore;
using memberworksAPI.Models;

namespace memberworksAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Person> Person { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<PersonRole> PersonRoles { get; set; }
    public DbSet<Programs> Programs { get; set; }
    public DbSet<PersonProgram> PersonPrograms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Person>()
            .HasIndex(p => p.email)
            .IsUnique();

        modelBuilder.Entity<Person>()
            .Property(p => p.email)
            .IsRequired();
        
        modelBuilder.Entity<Person>()
            .Property(p => p.firstName)
            .IsRequired();
        
        modelBuilder.Entity<Person>()
            .Property(p => p.lastName)
            .IsRequired();

        modelBuilder.Entity<Person>()
            .Property(p => p.createdAt)
            .HasDefaultValueSql("timezone('utc', now())");

        modelBuilder.Entity<Role>()
            .HasKey(r => r.Id);

        modelBuilder.Entity<Role>()
            .Property(r => r.role)
            .IsRequired();

        modelBuilder.Entity<PersonRole>()
            .HasKey(pr => new { pr.PersonId, pr.RoleId });

        modelBuilder.Entity<PersonRole>()
            .HasOne(pr => pr.Person)
            .WithMany(p => p.PersonRoles)
            .HasForeignKey(pr => pr.PersonId);

        modelBuilder.Entity<PersonRole>()
            .HasOne(pr => pr.Role)
            .WithMany(r => r.PersonRoles)
            .HasForeignKey(pr => pr.RoleId);

        modelBuilder.Entity<PersonRole>()
            .Property(pr => pr.createdAt)
            .HasDefaultValueSql("timezone('utc', now())");

        modelBuilder.Entity<PersonRole>()
            .HasIndex(pr => new { pr.PersonId, pr.RoleId })
            .IsUnique();

        modelBuilder.Entity<Programs>() 
            .HasKey(p => p.Id);

        modelBuilder.Entity<Programs>()
            .Property(p => p.name)
            .IsRequired();

        modelBuilder.Entity<Programs>()
            .Property(p => p.startDate)
            .IsRequired();

        modelBuilder.Entity<Programs>()
            .Property(p => p.endDate)
            .IsRequired();
        
        modelBuilder.Entity<PersonProgram>()
            .HasKey(pp => new { pp.PersonId, pp.ProgramId });

        modelBuilder.Entity<PersonProgram>()
            .HasOne(pp => pp.Person)
            .WithMany(pro => pro.PersonPrograms)
            .HasForeignKey(pp => pp.PersonId);

        modelBuilder.Entity<PersonProgram>()
            .HasOne(pp => pp.Program)
            .WithMany(pp=> pp.PersonPrograms)
            .HasForeignKey(pp => pp.ProgramId);

        modelBuilder.Entity<PersonProgram>()
            .Property(pp => pp.createdAt)
            .HasDefaultValueSql("timezone('utc', now())");
        
        modelBuilder.Entity<PersonProgram>()
            .HasIndex(pp => new { pp.PersonId, pp.ProgramId })
            .IsUnique();
        
        modelBuilder.Entity<Person>()
            .ToTable("person")                
            .HasKey(p => p.Id);
        
        modelBuilder.Entity<Role>()
            .ToTable("role")
            .HasKey(r => r.Id);

        modelBuilder.Entity<PersonRole>()
            .ToTable("person_role")
            .HasKey(pr => new { pr.PersonId, pr.RoleId });

        modelBuilder.Entity<Programs>()
            .ToTable("program")
            .HasKey(p => p.Id);

        modelBuilder.Entity<PersonProgram>()
            .ToTable("person_program")
            .HasKey(pp => new { pp.PersonId, pp.ProgramId });

    }
    
    
    
}