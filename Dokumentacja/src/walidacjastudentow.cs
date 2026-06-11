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