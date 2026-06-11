using LanguageSchoolManager.Data;
using LanguageSchoolManager.Models;
using Microsoft.EntityFrameworkCore;

namespace LanguageSchoolManager.Services
{
    public class SchoolService
    {
        public void CreateDatabase()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            SeedData(db);
        }

        private void SeedData(AppDbContext db)
        {
            if (db.Students.Any())
                return;

            var student1 = new Student
            {
                FirstName = "Jan",
                LastName = "Kowalski",
                Phone = "500100200",
                Email = "jan@example.com"
            };

            var student2 = new Student
            {
                FirstName = "Anna",
                LastName = "Nowak",
                Phone = "600300400",
                Email = "anna@example.com"
            };

            var teacher1 = new Teacher
            {
                FirstName = "Piotr",
                LastName = "Zieliński",
                Email = "piotr@example.com",
                Specialization = "Język angielski"
            };

            var teacher2 = new Teacher
            {
                FirstName = "Maria",
                LastName = "Wiśniewska",
                Email = "maria@example.com",
                Specialization = "Język niemiecki"
            };

            var course1 = new Course
            {
                Name = "Kurs podstawowy",
                Language = "Angielski",
                Level = "A1",
                Price = 900
            };

            var course2 = new Course
            {
                Name = "Kurs średniozaawansowany",
                Language = "Niemiecki",
                Level = "B1",
                Price = 1200
            };

            db.Students.AddRange(student1, student2);
            db.Teachers.AddRange(teacher1, teacher2);
            db.Courses.AddRange(course1, course2);
            db.SaveChanges();

            var group1 = new CourseGroup
            {
                Name = "Grupa A1-1",
                CourseId = course1.CourseId,
                TeacherId = teacher1.TeacherId,
                MaxStudents = 12
            };

            var group2 = new CourseGroup
            {
                Name = "Grupa B1-1",
                CourseId = course2.CourseId,
                TeacherId = teacher2.TeacherId,
                MaxStudents = 10
            };

            db.CourseGroups.AddRange(group1, group2);
            db.SaveChanges();
        }

        public List<Student> GetStudents()
        {
            using var db = new AppDbContext();
            return db.Students.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToList();
        }

        public void AddStudent(Student student)
        {
            using var db = new AppDbContext();
            db.Students.Add(student);
            db.SaveChanges();
        }

        public void UpdateStudent(Student student)
        {
            using var db = new AppDbContext();
            db.Students.Update(student);
            db.SaveChanges();
        }

        public void DeleteStudent(Student student)
        {
            using var db = new AppDbContext();
            var entity = new Student { StudentId = student.StudentId };
            db.Students.Attach(entity);
            db.Students.Remove(entity);
            db.SaveChanges();
        }

        public List<Teacher> GetTeachers()
        {
            using var db = new AppDbContext();
            return db.Teachers.OrderBy(t => t.LastName).ThenBy(t => t.FirstName).ToList();
        }

        public void AddTeacher(Teacher teacher)
        {
            using var db = new AppDbContext();
            db.Teachers.Add(teacher);
            db.SaveChanges();
        }

        public void UpdateTeacher(Teacher teacher)
        {
            using var db = new AppDbContext();
            db.Teachers.Update(teacher);
            db.SaveChanges();
        }

        public void DeleteTeacher(Teacher teacher)
        {
            using var db = new AppDbContext();
            var entity = new Teacher { TeacherId = teacher.TeacherId };
            db.Teachers.Attach(entity);
            db.Teachers.Remove(entity);
            db.SaveChanges();
        }

        public List<Course> GetCourses()
        {
            using var db = new AppDbContext();
            return db.Courses.OrderBy(c => c.Language).ThenBy(c => c.Level).ToList();
        }

        public void AddCourse(Course course)
        {
            using var db = new AppDbContext();
            db.Courses.Add(course);
            db.SaveChanges();
        }

        public void UpdateCourse(Course course)
        {
            using var db = new AppDbContext();
            db.Courses.Update(course);
            db.SaveChanges();
        }

        public void DeleteCourse(Course course)
        {
            using var db = new AppDbContext();
            var entity = new Course { CourseId = course.CourseId };
            db.Courses.Attach(entity);
            db.Courses.Remove(entity);
            db.SaveChanges();
        }

        public List<CourseGroup> GetGroups()
        {
            using var db = new AppDbContext();
            return db.CourseGroups
                .Include(g => g.Course)
                .Include(g => g.Teacher)
                .OrderBy(g => g.Name)
                .ToList();
        }

        public void AddGroup(CourseGroup group)
        {
            using var db = new AppDbContext();
            db.CourseGroups.Add(group);
            db.SaveChanges();
        }

        public void DeleteGroup(CourseGroup group)
        {
            using var db = new AppDbContext();
            var entity = new CourseGroup { CourseGroupId = group.CourseGroupId };
            db.CourseGroups.Attach(entity);
            db.CourseGroups.Remove(entity);
            db.SaveChanges();
        }

        public List<Enrollment> GetEnrollments()
        {
            using var db = new AppDbContext();
            return db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.CourseGroup)
                    .ThenInclude(g => g.Course)
                .OrderBy(e => e.Student.LastName)
                .ThenBy(e => e.Student.FirstName)
                .ToList();
        }

        public bool AddEnrollment(Enrollment enrollment)
        {
            using var db = new AppDbContext();

            bool exists = db.Enrollments.Any(e =>
                e.StudentId == enrollment.StudentId &&
                e.CourseGroupId == enrollment.CourseGroupId);

            if (exists)
                return false;

            int currentStudents = db.Enrollments.Count(e => e.CourseGroupId == enrollment.CourseGroupId);
            int maxStudents = db.CourseGroups
                .Where(g => g.CourseGroupId == enrollment.CourseGroupId)
                .Select(g => g.MaxStudents)
                .FirstOrDefault();

            if (maxStudents > 0 && currentStudents >= maxStudents)
                return false;

            db.Enrollments.Add(enrollment);
            db.SaveChanges();
            return true;
        }

        public void DeleteEnrollment(Enrollment enrollment)
        {
            using var db = new AppDbContext();
            var entity = new Enrollment { EnrollmentId = enrollment.EnrollmentId };
            db.Enrollments.Attach(entity);
            db.Enrollments.Remove(entity);
            db.SaveChanges();
        }

        public void ToggleEnrollmentActivity(Enrollment enrollment)
        {
            using var db = new AppDbContext();
            var item = db.Enrollments.FirstOrDefault(e => e.EnrollmentId == enrollment.EnrollmentId);
            if (item == null)
                return;
            item.IsActive = !item.IsActive;
            db.SaveChanges();
        }

        public List<Payment> GetPayments()
        {
            using var db = new AppDbContext();
            return db.Payments
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.CourseGroup)
                        .ThenInclude(g => g.Course)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();
        }

        public void AddPayment(Payment payment)
        {
            using var db = new AppDbContext();
            var enrollment = db.Enrollments.FirstOrDefault(e => e.EnrollmentId == payment.EnrollmentId);
            if (enrollment == null)
                return;
            if (!enrollment.IsActive)
                throw new Exception("Nie można przypisać płatności do nieaktywnego ucznia.");
            db.Payments.Add(payment);
            db.SaveChanges();
        }

        public void DeletePayment(Payment payment)
        {
            using var db = new AppDbContext();
            var entity = new Payment { PaymentId = payment.PaymentId };
            db.Payments.Attach(entity);
            db.Payments.Remove(entity);
            db.SaveChanges();
        }

        public void TogglePaymentStatus(Payment payment)
        {
            using var db = new AppDbContext();
            var item = db.Payments.FirstOrDefault(p => p.PaymentId == payment.PaymentId);
            if (item == null)
                return;
            item.IsPaid = !item.IsPaid;
            db.SaveChanges();
        }

        public int GetStudentsCount()
        {
            using var db = new AppDbContext();
            return db.Students.Count();
        }

        public int GetTeachersCount()
        {
            using var db = new AppDbContext();
            return db.Teachers.Count();
        }

        public int GetCoursesCount()
        {
            using var db = new AppDbContext();
            return db.Courses.Count();
        }

        public int GetGroupsCount()
        {
            using var db = new AppDbContext();
            return db.CourseGroups.Count();
        }

        public int GetEnrollmentsCount()
        {
            using var db = new AppDbContext();
            return db.Enrollments.Count();
        }

        public decimal GetPaidSum()
        {
            using var db = new AppDbContext();
            return db.Payments
                .Where(p => p.IsPaid)
                .Sum(p => (decimal?)p.Amount) ?? 0;
        }

        public decimal GetUnpaidSum()
        {
            using var db = new AppDbContext();
            return db.Payments
                .Where(p => !p.IsPaid)
                .Sum(p => (decimal?)p.Amount) ?? 0;
        }
    }
}
