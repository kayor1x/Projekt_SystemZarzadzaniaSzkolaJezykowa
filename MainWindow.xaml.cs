using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using LanguageSchoolManager.Models;
using LanguageSchoolManager.Services;

namespace LanguageSchoolManager
{
    public partial class MainWindow : Window
    {
        private readonly SchoolService _service = new SchoolService();

        private Student? _selectedStudent;
        private Teacher? _selectedTeacher;
        private Course? _selectedCourse;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                _service.CreateDatabase();
                GroupStartDatePicker.SelectedDate = DateTime.Now;
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd podczas uruchamiania aplikacji:\n" + ex.Message);
            }
        }

        private void LoadAllData()
        {
            LoadStudents();
            LoadTeachers();
            LoadCourses();
            LoadGroups();
            LoadEnrollments();
            LoadPayments();
            LoadStats();
        }

        private void LoadStudents()
        {
            var students = _service.GetStudents();
            StudentsGrid.ItemsSource = students;
            EnrollmentStudentCombo.ItemsSource = students;
        }

        private void LoadTeachers()
        {
            var teachers = _service.GetTeachers();
            TeachersGrid.ItemsSource = teachers;
            GroupTeacherCombo.ItemsSource = teachers;
        }

        private void LoadCourses()
        {
            var courses = _service.GetCourses();
            CoursesGrid.ItemsSource = courses;
            GroupCourseCombo.ItemsSource = courses;
        }

        private void LoadGroups()
        {
            var groups = _service.GetGroups();
            GroupsGrid.ItemsSource = groups;
            EnrollmentGroupCombo.ItemsSource = groups;
        }

        private void LoadEnrollments()
        {
            var enrollments = _service.GetEnrollments();
            EnrollmentsGrid.ItemsSource = enrollments;
            PaymentEnrollmentCombo.ItemsSource = enrollments
                .Where(e => e.IsActive)
                .ToList();
        }

        private void LoadPayments()
        {
            PaymentsGrid.ItemsSource = _service.GetPayments();
        }

        private void LoadStats()
        {
            HomeStatsTextBlock.Text =
                $"Liczba uczniów: {_service.GetStudentsCount()}\n" +
                $"Liczba lektorów: {_service.GetTeachersCount()}\n" +
                $"Liczba kursów: {_service.GetCoursesCount()}\n" +
                $"Liczba grup: {_service.GetGroupsCount()}\n" +
                $"Liczba zapisów: {_service.GetEnrollmentsCount()}\n" +
                $"Suma opłaconych płatności: {_service.GetPaidSum():N2} zł\n" +
                $"Suma nieopłaconych płatności: {_service.GetUnpaidSum():N2} zł";
        }

        private void SetError(Control control)
        {
            control.BorderBrush = Brushes.Red;
            control.BorderThickness = new Thickness(2);
        }

        private void ClearError(Control control)
        {
            control.ClearValue(Control.BorderBrushProperty);
            control.ClearValue(Control.BorderThicknessProperty);
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            int atIndex = email.IndexOf('@');
            int lastDotIndex = email.LastIndexOf('.');

            return atIndex > 0 &&
                   lastDotIndex > atIndex + 1 &&
                   lastDotIndex < email.Length - 1;
        }

        private int CountDigits(string text)
        {
            return text.Count(char.IsDigit);
        }

        private void ClearStudentErrors()
        {
            ClearError(StudentFirstNameBox);
            ClearError(StudentLastNameBox);
            ClearError(StudentPhoneBox);
            ClearError(StudentEmailBox);
        }

        private bool ValidateStudentData(int ignoredStudentId)
        {
            ClearStudentErrors();

            string firstName = StudentFirstNameBox.Text.Trim();
            string lastName = StudentLastNameBox.Text.Trim();
            string phone = StudentPhoneBox.Text.Trim();
            string email = StudentEmailBox.Text.Trim();
            string error = "";

            if (firstName == "")
            {
                SetError(StudentFirstNameBox);
                error += "- Podaj imię ucznia.\n";
            }

            if (lastName == "")
            {
                SetError(StudentLastNameBox);
                error += "- Podaj nazwisko ucznia.\n";
            }

            if (CountDigits(phone) < 9)
            {
                SetError(StudentPhoneBox);
                error += "- Numer telefonu ucznia musi mieć co najmniej 9 cyfr.\n";
            }

            if (!IsValidEmail(email))
            {
                SetError(StudentEmailBox);
                error += "- Email ucznia musi mieć poprawny format, np. jan@example.com.\n";
            }

            bool phoneExists = _service.GetStudents()
                .Any(s => s.StudentId != ignoredStudentId && s.Phone.Trim() == phone);

            if (phoneExists)
            {
                SetError(StudentPhoneBox);
                error += "- Taki numer telefonu jest już przypisany do innego ucznia.\n";
            }

            bool emailExists = _service.GetStudents()
                .Any(s => s.StudentId != ignoredStudentId && s.Email.Trim().Equals(email, StringComparison.OrdinalIgnoreCase));

            if (emailExists)
            {
                SetError(StudentEmailBox);
                error += "- Taki email jest już przypisany do innego ucznia.\n";
            }

            if (error != "")
            {
                MessageBox.Show("Popraw dane ucznia:\n" + error);
                return false;
            }

            return true;
        }

        private void ClearTeacherErrors()
        {
            ClearError(TeacherFirstNameBox);
            ClearError(TeacherLastNameBox);
            ClearError(TeacherEmailBox);
            ClearError(TeacherSpecializationBox);
        }

        private string GetTeacherSpecialization()
        {
            if (TeacherSpecializationBox.SelectedItem is ComboBoxItem item)
                return item.Content?.ToString() ?? "";

            return "";
        }

        private void SetTeacherSpecialization(string specialization)
        {
            foreach (ComboBoxItem item in TeacherSpecializationBox.Items)
            {
                if ((item.Content?.ToString() ?? "") == specialization)
                {
                    TeacherSpecializationBox.SelectedItem = item;
                    return;
                }
            }

            TeacherSpecializationBox.SelectedItem = null;
        }

        private bool ValidateTeacherData(int ignoredTeacherId)
        {
            ClearTeacherErrors();

            string firstName = TeacherFirstNameBox.Text.Trim();
            string lastName = TeacherLastNameBox.Text.Trim();
            string email = TeacherEmailBox.Text.Trim();
            string specialization = GetTeacherSpecialization();
            string error = "";

            if (firstName == "")
            {
                SetError(TeacherFirstNameBox);
                error += "- Podaj imię lektora.\n";
            }

            if (lastName == "")
            {
                SetError(TeacherLastNameBox);
                error += "- Podaj nazwisko lektora.\n";
            }

            if (!IsValidEmail(email))
            {
                SetError(TeacherEmailBox);
                error += "- Email lektora musi mieć poprawny format, np. lektor@example.com.\n";
            }

            if (specialization == "")
            {
                SetError(TeacherSpecializationBox);
                error += "- Wybierz specjalizację lektora.\n";
            }

            bool emailExists = _service.GetTeachers()
                .Any(t => t.TeacherId != ignoredTeacherId && t.Email.Trim().Equals(email, StringComparison.OrdinalIgnoreCase));

            if (emailExists)
            {
                SetError(TeacherEmailBox);
                error += "- Taki email jest już przypisany do innego lektora.\n";
            }

            if (error != "")
            {
                MessageBox.Show("Popraw dane lektora:\n" + error);
                return false;
            }

            return true;
        }

        private void ClearCourseErrors()
        {
            ClearError(CourseNameBox);
            ClearError(CourseLanguageBox);
            ClearError(CourseLevelBox);
            ClearError(CoursePriceBox);
        }

        private bool ValidateCourseData(out decimal price)
        {
            ClearCourseErrors();
            price = 0;

            string error = "";

            if (CourseNameBox.Text.Trim() == "")
            {
                SetError(CourseNameBox);
                error += "- Podaj nazwę kursu.\n";
            }

            if (CourseLanguageBox.Text.Trim() == "")
            {
                SetError(CourseLanguageBox);
                error += "- Podaj język kursu.\n";
            }

            if (CourseLevelBox.Text.Trim() == "")
            {
                SetError(CourseLevelBox);
                error += "- Podaj poziom kursu.\n";
            }

            if (!decimal.TryParse(CoursePriceBox.Text.Trim(), out price) || price <= 0)
            {
                SetError(CoursePriceBox);
                error += "- Cena musi być liczbą większą od 0.\n";
            }

            if (error != "")
            {
                MessageBox.Show("Popraw dane kursu:\n" + error);
                return false;
            }

            return true;
        }

        private void ClearGroupErrors()
        {
            ClearError(GroupNameBox);
            ClearError(GroupCourseCombo);
            ClearError(GroupTeacherCombo);
            ClearError(GroupMaxStudentsBox);
        }

        private bool ValidateGroupData(out int maxStudents)
        {
            ClearGroupErrors();
            maxStudents = 0;
            string error = "";

            if (GroupNameBox.Text.Trim() == "")
            {
                SetError(GroupNameBox);
                error += "- Podaj nazwę grupy.\n";
            }

            if (GroupCourseCombo.SelectedItem == null)
            {
                SetError(GroupCourseCombo);
                error += "- Wybierz kurs.\n";
            }

            if (GroupTeacherCombo.SelectedItem == null)
            {
                SetError(GroupTeacherCombo);
                error += "- Wybierz lektora.\n";
            }

            if (!int.TryParse(GroupMaxStudentsBox.Text.Trim(), out maxStudents) || maxStudents <= 0)
            {
                SetError(GroupMaxStudentsBox);
                error += "- Limit miejsc musi być liczbą większą od 0.\n";
            }

            if (error != "")
            {
                MessageBox.Show("Popraw dane grupy:\n" + error);
                return false;
            }

            return true;
        }

        private void StudentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedStudent = StudentsGrid.SelectedItem as Student;

            if (_selectedStudent == null)
                return;

            StudentFirstNameBox.Text = _selectedStudent.FirstName;
            StudentLastNameBox.Text = _selectedStudent.LastName;
            StudentPhoneBox.Text = _selectedStudent.Phone;
            StudentEmailBox.Text = _selectedStudent.Email;
            ClearStudentErrors();
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateStudentData(0))
                return;

            var student = new Student
            {
                FirstName = StudentFirstNameBox.Text.Trim(),
                LastName = StudentLastNameBox.Text.Trim(),
                Phone = StudentPhoneBox.Text.Trim(),
                Email = StudentEmailBox.Text.Trim()
            };

            _service.AddStudent(student);
            ClearStudentForm();
            LoadAllData();
        }

        private void UpdateStudent_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStudent == null)
            {
                MessageBox.Show("Zaznacz ucznia.");
                return;
            }

            if (!ValidateStudentData(_selectedStudent.StudentId))
                return;

            _selectedStudent.FirstName = StudentFirstNameBox.Text.Trim();
            _selectedStudent.LastName = StudentLastNameBox.Text.Trim();
            _selectedStudent.Phone = StudentPhoneBox.Text.Trim();
            _selectedStudent.Email = StudentEmailBox.Text.Trim();

            _service.UpdateStudent(_selectedStudent);
            ClearStudentForm();
            LoadAllData();
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStudent == null)
            {
                MessageBox.Show("Zaznacz ucznia.");
                return;
            }

            try
            {
                _service.DeleteStudent(_selectedStudent);
                ClearStudentForm();
                LoadAllData();
            }
            catch
            {
                MessageBox.Show("Nie można usunąć ucznia, ponieważ ma zapis do grupy.");
            }
        }

        private void ClearStudent_Click(object sender, RoutedEventArgs e)
        {
            ClearStudentForm();
        }

        private void ClearStudentForm()
        {
            StudentFirstNameBox.Text = "";
            StudentLastNameBox.Text = "";
            StudentPhoneBox.Text = "";
            StudentEmailBox.Text = "";
            ClearStudentErrors();
            _selectedStudent = null;
            StudentsGrid.SelectedItem = null;
        }

        private void TeachersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedTeacher = TeachersGrid.SelectedItem as Teacher;

            if (_selectedTeacher == null)
                return;

            TeacherFirstNameBox.Text = _selectedTeacher.FirstName;
            TeacherLastNameBox.Text = _selectedTeacher.LastName;
            TeacherEmailBox.Text = _selectedTeacher.Email;
            SetTeacherSpecialization(_selectedTeacher.Specialization);
            ClearTeacherErrors();
        }

        private void AddTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateTeacherData(0))
                return;

            var teacher = new Teacher
            {
                FirstName = TeacherFirstNameBox.Text.Trim(),
                LastName = TeacherLastNameBox.Text.Trim(),
                Email = TeacherEmailBox.Text.Trim(),
                Specialization = GetTeacherSpecialization()
            };

            _service.AddTeacher(teacher);
            ClearTeacherForm();
            LoadAllData();
        }

        private void UpdateTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTeacher == null)
            {
                MessageBox.Show("Zaznacz lektora.");
                return;
            }

            if (!ValidateTeacherData(_selectedTeacher.TeacherId))
                return;

            _selectedTeacher.FirstName = TeacherFirstNameBox.Text.Trim();
            _selectedTeacher.LastName = TeacherLastNameBox.Text.Trim();
            _selectedTeacher.Email = TeacherEmailBox.Text.Trim();
            _selectedTeacher.Specialization = GetTeacherSpecialization();

            _service.UpdateTeacher(_selectedTeacher);
            ClearTeacherForm();
            LoadAllData();
        }

        private void DeleteTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTeacher == null)
            {
                MessageBox.Show("Zaznacz lektora.");
                return;
            }

            try
            {
                _service.DeleteTeacher(_selectedTeacher);
                ClearTeacherForm();
                LoadAllData();
            }
            catch
            {
                MessageBox.Show("Nie można usunąć lektora, ponieważ prowadzi grupę.");
            }
        }

        private void ClearTeacher_Click(object sender, RoutedEventArgs e)
        {
            ClearTeacherForm();
        }

        private void ClearTeacherForm()
        {
            TeacherFirstNameBox.Text = "";
            TeacherLastNameBox.Text = "";
            TeacherEmailBox.Text = "";
            TeacherSpecializationBox.SelectedItem = null;
            ClearTeacherErrors();
            _selectedTeacher = null;
            TeachersGrid.SelectedItem = null;
        }

        private void CoursesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedCourse = CoursesGrid.SelectedItem as Course;

            if (_selectedCourse == null)
                return;

            CourseNameBox.Text = _selectedCourse.Name;
            CourseLanguageBox.Text = _selectedCourse.Language;
            CourseLevelBox.Text = _selectedCourse.Level;
            CoursePriceBox.Text = _selectedCourse.Price.ToString();
            ClearCourseErrors();
        }

        private void AddCourse_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateCourseData(out decimal price))
                return;

            var course = new Course
            {
                Name = CourseNameBox.Text.Trim(),
                Language = CourseLanguageBox.Text.Trim(),
                Level = CourseLevelBox.Text.Trim(),
                Price = price
            };

            _service.AddCourse(course);
            ClearCourseForm();
            LoadAllData();
        }

        private void UpdateCourse_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCourse == null)
            {
                MessageBox.Show("Zaznacz kurs.");
                return;
            }

            if (!ValidateCourseData(out decimal price))
                return;

            _selectedCourse.Name = CourseNameBox.Text.Trim();
            _selectedCourse.Language = CourseLanguageBox.Text.Trim();
            _selectedCourse.Level = CourseLevelBox.Text.Trim();
            _selectedCourse.Price = price;

            _service.UpdateCourse(_selectedCourse);
            ClearCourseForm();
            LoadAllData();
        }

        private void DeleteCourse_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCourse == null)
            {
                MessageBox.Show("Zaznacz kurs.");
                return;
            }

            try
            {
                _service.DeleteCourse(_selectedCourse);
                ClearCourseForm();
                LoadAllData();
            }
            catch
            {
                MessageBox.Show("Nie można usunąć kursu, ponieważ ma przypisaną grupę.");
            }
        }

        private void ClearCourse_Click(object sender, RoutedEventArgs e)
        {
            ClearCourseForm();
        }

        private void ClearCourseForm()
        {
            CourseNameBox.Text = "";
            CourseLanguageBox.Text = "";
            CourseLevelBox.Text = "";
            CoursePriceBox.Text = "";
            ClearCourseErrors();
            _selectedCourse = null;
            CoursesGrid.SelectedItem = null;
        }

        private void AddGroup_Click(object sender, RoutedEventArgs e)
        {
            var selectedCourse = GroupCourseCombo.SelectedItem as Course;
            var selectedTeacher = GroupTeacherCombo.SelectedItem as Teacher;

            if (!ValidateGroupData(out int maxStudents))
                return;

            var group = new CourseGroup
            {
                Name = GroupNameBox.Text.Trim(),
                CourseId = selectedCourse!.CourseId,
                TeacherId = selectedTeacher!.TeacherId,
                MaxStudents = maxStudents,
                StartDate = GroupStartDatePicker.SelectedDate ?? DateTime.Now
            };

            _service.AddGroup(group);

            GroupNameBox.Text = "";
            GroupMaxStudentsBox.Text = "";
            GroupStartDatePicker.SelectedDate = DateTime.Now;
            ClearGroupErrors();

            LoadAllData();
        }

        private void DeleteGroup_Click(object sender, RoutedEventArgs e)
        {
            var selectedGroup = GroupsGrid.SelectedItem as CourseGroup;

            if (selectedGroup == null)
            {
                MessageBox.Show("Zaznacz grupę.");
                return;
            }

            try
            {
                _service.DeleteGroup(selectedGroup);
                LoadAllData();
            }
            catch
            {
                MessageBox.Show("Nie można usunąć grupy, ponieważ są do niej zapisani uczniowie.");
            }
        }

        private void AddEnrollment_Click(object sender, RoutedEventArgs e)
        {
            ClearError(EnrollmentStudentCombo);
            ClearError(EnrollmentGroupCombo);

            var selectedStudent = EnrollmentStudentCombo.SelectedItem as Student;
            var selectedGroup = EnrollmentGroupCombo.SelectedItem as CourseGroup;
            string error = "";

            if (selectedStudent == null)
            {
                SetError(EnrollmentStudentCombo);
                error += "- Wybierz ucznia.\n";
            }

            if (selectedGroup == null)
            {
                SetError(EnrollmentGroupCombo);
                error += "- Wybierz grupę.\n";
            }

            if (error != "")
            {
                MessageBox.Show("Popraw dane zapisu:\n" + error);
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = selectedStudent!.StudentId,
                CourseGroupId = selectedGroup!.CourseGroupId,
                IsActive = true,
                EnrollmentDate = DateTime.Now
            };

            bool result = _service.AddEnrollment(enrollment);

            if (!result)
            {
                SetError(EnrollmentStudentCombo);
                SetError(EnrollmentGroupCombo);
                MessageBox.Show("Nie można dodać zapisu. Uczeń może już być w tej grupie albo grupa jest pełna.");
                return;
            }

            LoadAllData();
        }

        private void DeleteEnrollment_Click(object sender, RoutedEventArgs e)
        {
            var selectedEnrollment = EnrollmentsGrid.SelectedItem as Enrollment;

            if (selectedEnrollment == null)
            {
                MessageBox.Show("Zaznacz zapis.");
                return;
            }

            try
            {
                _service.DeleteEnrollment(selectedEnrollment);
                LoadAllData();
            }
            catch
            {
                MessageBox.Show("Nie można usunąć zapisu, ponieważ ma płatności.");
            }
        }

        private void ToggleEnrollmentActivity_Click(object sender, RoutedEventArgs e)
        {
            var selectedEnrollment = EnrollmentsGrid.SelectedItem as Enrollment;
            if (selectedEnrollment == null)
            {
                MessageBox.Show("Zaznacz zapis ucznia.");
                return;
            }
            _service.ToggleEnrollmentActivity(selectedEnrollment);
            LoadAllData();
        }

        private void AddPayment_Click(object sender, RoutedEventArgs e)
        {
            var selectedEnrollment = PaymentEnrollmentCombo.SelectedItem as Enrollment;

            if (selectedEnrollment == null)
            {
                MessageBox.Show("Wybierz aktywny zapis.");
                return;
            }

            if (!selectedEnrollment.IsActive)
            {
                MessageBox.Show("Nie można dodać płatności do nieaktywnego ucznia.");
                return;
            }

            if (!decimal.TryParse(PaymentAmountBox.Text, out decimal amount))
            {
                MessageBox.Show("Kwota musi być liczbą.");
                return;
            }

            if (amount < 0)
            {
                MessageBox.Show("Kwota płatności nie może być ujemna.");
                return;
            }

            try
            {
                var payment = new Payment
                {
                    EnrollmentId = selectedEnrollment.EnrollmentId,
                    Amount = amount,
                    IsPaid = PaymentPaidCheckBox.IsChecked == true,
                    PaymentDate = DateTime.Now
                };

                _service.AddPayment(payment);

                PaymentAmountBox.Text = "";
                PaymentPaidCheckBox.IsChecked = false;

                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeletePayment_Click(object sender, RoutedEventArgs e)
        {
            var selectedPayment = PaymentsGrid.SelectedItem as Payment;

            if (selectedPayment == null)
            {
                MessageBox.Show("Zaznacz płatność.");
                return;
            }

            _service.DeletePayment(selectedPayment);
            LoadAllData();
        }

        private void TogglePaymentStatus_Click(object sender, RoutedEventArgs e)
        {
            var selectedPayment = PaymentsGrid.SelectedItem as Payment;

            if (selectedPayment == null)
            {
                MessageBox.Show("Zaznacz płatność.");
                return;
            }

            _service.TogglePaymentStatus(selectedPayment);

            LoadAllData();
        }

        private void HideAllPanels()
        {
            HomePanel.Visibility = Visibility.Collapsed;
            StudentsPanel.Visibility = Visibility.Collapsed;
            TeachersPanel.Visibility = Visibility.Collapsed;
            CoursesPanel.Visibility = Visibility.Collapsed;
            GroupsPanel.Visibility = Visibility.Collapsed;
            EnrollmentsPanel.Visibility = Visibility.Collapsed;
            PaymentsPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowPanel(FrameworkElement panel)
        {
            HideAllPanels();
            panel.Visibility = Visibility.Visible;
        }

        private void ShowHome_Click(object sender, RoutedEventArgs e)
        {
            LoadStats();
            ShowPanel(HomePanel);
        }

        private void ShowStudents_Click(object sender, RoutedEventArgs e)
        {
            ShowPanel(StudentsPanel);
        }

        private void ShowTeachers_Click(object sender, RoutedEventArgs e)
        {
            ShowPanel(TeachersPanel);
        }

        private void ShowCourses_Click(object sender, RoutedEventArgs e)
        {
            ShowPanel(CoursesPanel);
        }

        private void ShowGroups_Click(object sender, RoutedEventArgs e)
        {
            ShowPanel(GroupsPanel);
        }

        private void ShowEnrollments_Click(object sender, RoutedEventArgs e)
        {
            ShowPanel(EnrollmentsPanel);
        }

        private void ShowPayments_Click(object sender, RoutedEventArgs e)
        {
            ShowPanel(PaymentsPanel);
        }
    }
}
