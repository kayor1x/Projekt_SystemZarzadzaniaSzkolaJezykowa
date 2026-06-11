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