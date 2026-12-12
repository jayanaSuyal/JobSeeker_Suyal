using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.Entities;

/// <summary>A vacancy category such as Information Technology or Hospitality.</summary>
public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(90)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    /// <summary>Key used by the interface to pick an icon for the category.</summary>
    [StringLength(40)]
    public string? IconKey { get; set; }

    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}
