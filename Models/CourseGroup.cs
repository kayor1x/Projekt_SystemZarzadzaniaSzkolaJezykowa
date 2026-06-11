using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LanguageSchoolManager.Models
{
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

        [NotMapped]
        public string DisplayName
        {
            get
            {
                if (Course == null)
                    return Name;

                return $"{Name} - {Course.Language} {Course.Level}";
            }
        }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
