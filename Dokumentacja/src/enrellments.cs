public List<Enrollment> GetEnrollments()
{
    using var db = new AppDbContext();

    return db.Enrollments
        .Include(e => e.Student)
        .Include(e => e.CourseGroup)
        .ThenInclude(g => g.Course)
        .OrderBy(e => e.Student.LastName)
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