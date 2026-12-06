using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolPortal.Api.Models;

/// <summary>
/// CODE FIRST entity for dbo.Courses.
/// The foreign key CreatedByUserId + the CreatedBy navigation property
/// make EF create the relationship Users (1) ---- (many) Courses.
/// </summary>
[Table("Courses")]
public class Course
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]                       // nullable string -> NULL allowed
    public string? Description { get; set; }

    [Range(1, 10)]                          // validation rule; the DB CHECK constraint is added with Fluent API
    public int Credits { get; set; }

  

    // ----- relationship -----
    public int CreatedByUserId { get; set; }            // foreign key column

    [ForeignKey(nameof(CreatedByUserId))]
    public User? CreatedBy { get; set; }                // navigation property (used with .Include)

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
