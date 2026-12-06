using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolPortal.Api.Models;

/// <summary>
/// CODE FIRST: this C# class IS the table design.
/// EF Core reads the class + its attributes and creates dbo.Users through a migration.
/// Data Annotations ([Required], [MaxLength]...) set column rules here;
/// the rest (unique email, defaults, check constraint) is in AppDbContext (Fluent API).
/// </summary>
[Table("Users")]
public class User
{
    [Key]                                   // primary key (IDENTITY 1,1 by convention)
    public int Id { get; set; }

    [Required, MaxLength(100)]              // NVARCHAR(100) NOT NULL
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "date")]             // DATE instead of DATETIME2
    public DateTime DateOfBirth { get; set; }

    [Required, MaxLength(10)]               // "Student" or "Teacher"
    public string Designation { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(200)]              // BCrypt hash, never the plain password
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    /// <summary>Navigation property: the courses this user (a Teacher) created. One User -> many Courses.</summary>
    public ICollection<Course> CoursesCreated { get; set; } = new List<Course>();
}
