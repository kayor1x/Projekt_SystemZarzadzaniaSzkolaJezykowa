using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LanguageSchoolManager.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        [Required]
        [MaxLength(80)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(40)]
        public string Language { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Level { get; set; } = string.Empty;

        public decimal Price { get; set; }

        [NotMapped]
        public string DisplayName => $"{Name} - {Language} {Level}";

        public ICollection<CourseGroup> CourseGroups { get; set; } = new List<CourseGroup>();
    }
}
