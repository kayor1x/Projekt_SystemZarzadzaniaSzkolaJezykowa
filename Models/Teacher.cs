using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LanguageSchoolManager.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(80)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(80)]
        public string Specialization { get; set; } = string.Empty;

        [NotMapped]
        public string FullName => FirstName + " " + LastName;

        public ICollection<CourseGroup> CourseGroups { get; set; } = new List<CourseGroup>();
    }
}
