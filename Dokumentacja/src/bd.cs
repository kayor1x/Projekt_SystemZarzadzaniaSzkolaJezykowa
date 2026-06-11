modelBuilder.Entity<CourseGroup>()
    .HasOne(g => g.Course)
    .WithMany(c => c.CourseGroups)
    .HasForeignKey(g => g.CourseId)
    .OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<CourseGroup>()
    .HasOne(g => g.Teacher)
    .WithMany(t => t.CourseGroups)
    .HasForeignKey(g => g.TeacherId)
    .OnDelete(DeleteBehavior.Restrict);

public class CourseGroup
{
    public int CourseGroupId { get; set; }

    [Required]
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    public int MaxStudents { get; set; }

    public DateTime StartDate { get; set; } = DateTime.Now;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;    
