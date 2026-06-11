using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LanguageSchoolManager.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(80)]
        public string Email { get; set; } = string.Empty;

        [NotMapped]
        public string FullName => FirstName + " " + LastName;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
