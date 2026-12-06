using Microsoft.EntityFrameworkCore;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Data;

/// <summary>
/// The DbContext is the central EF Core class:
///  - each DbSet&lt;T&gt; becomes a table,
///  - OnModelCreating configures the schema with the FLUENT API,
///  - HasData adds SEED DATA that a migration inserts.
/// "Add-Migration" compares this model with the last migration and writes the C# steps
/// to change the database; "Update-Database" runs them against SQL Server.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------------- Users ----------------
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();                                   // UNIQUE email

            entity.Property(u => u.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");   // DEFAULT

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Users_Designation", "[Designation] IN ('Student', 'Teacher')"));      // CHECK
        });

        // ---------------- Courses ----------------
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasIndex(c => c.Code).IsUnique();                                    // UNIQUE code

            entity.Property(c => c.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Courses_Credits", "[Credits] BETWEEN 1 AND 10"));

            // Relationship: one User (teacher) creates many Courses.
            // Restrict = you cannot delete a user who still has courses.
            entity.HasOne(c => c.CreatedBy)
                  .WithMany(u => u.CoursesCreated)
                  .HasForeignKey(c => c.CreatedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------------- Seed data ----------------
        // Values must be FIXED (no DateTime.Now, no hashing at runtime), otherwise
        // every Add-Migration would think the data changed.
        var seededAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // (an anonymous object is used for the user so EF never sees its CoursesCreated collection)
        modelBuilder.Entity<User>().HasData(new
        {
            Id = 1,
            Name = "Demo Teacher",
            DateOfBirth = new DateTime(1985, 6, 15),
            Designation = Roles.Teacher,
            Email = "teacher@school.com",
            // BCrypt hash of the password "Teacher@123"
            PasswordHash = "$2a$11$HjZ8nyF5YMOLB5qDeK4YXOTeaS8qyvf640jQCbLY2QrDEX53lx8uq",
            CreatedAt = seededAt
        });

        modelBuilder.Entity<Course>().HasData(
            new Course
            {
                Id = 1, Code = "CS101", Title = "Introduction to Programming",
                Description = "Variables, loops and functions in C#. No experience needed.",
                Credits = 3, CreatedByUserId = 1, CreatedAt = seededAt
            },
            new Course
            {
                Id = 2, Code = "DB110", Title = "Database Design with SQL Server",
                Description = "Tables, keys, normalization, joins and Entity Framework Core.",
                Credits = 4, CreatedByUserId = 1, CreatedAt = seededAt
            },
            new Course
            {
                Id = 3, Code = "WEB150", Title = "Web Development with React",
                Description = "Components, state, hooks and calling a Web API with Axios.",
                Credits = 4, CreatedByUserId = 1, CreatedAt = seededAt
            });
    }
}
