using System.ComponentModel.DataAnnotations.Schema;

namespace LanguageSchoolManager.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int CourseGroupId { get; set; }
        public CourseGroup CourseGroup { get; set; } = null!;

        [NotMapped]
        public string DisplayName
        {
            get
            {
                if (Student == null || CourseGroup == null)
                    return "Zapis";

                return $"{Student.FullName} → {CourseGroup.Name}";
            }
        }

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
