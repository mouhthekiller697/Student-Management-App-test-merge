using System.Net.Mail;

namespace StudentManagementSqlMode;

internal static class StudentValidation
{
    internal static string? Validate(string firstName, string lastName, DateTime birthDate, string address, string email)
    {
        if (!IsValidName(firstName))
        {
            return "First name must contain letters and may include spaces, hyphens, or apostrophes.";
        }

        if (firstName.Length > 50)
        {
            return "First name must be 50 characters or fewer.";
        }

        if (!IsValidName(lastName))
        {
            return "Last name must contain letters and may include spaces, hyphens, or apostrophes.";
        }

        if (lastName.Length > 50)
        {
            return "Last name must be 50 characters or fewer.";
        }

        DateTime today = DateTime.Today;
        if (birthDate.Date > today)
        {
            return "Birth date cannot be in the future.";
        }

        int age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age))
        {
            age--;
        }

        if (age < 17 || age > 30)
        {
            return "Age must be between 17 and 30.";
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            return "Address cannot be empty.";
        }

        if (address.Length > 200)
        {
            return "Address must be 200 characters or fewer.";
        }

        if (!MailAddress.TryCreate(email, out MailAddress? parsedEmail)
            || !string.Equals(parsedEmail.Address, email, StringComparison.OrdinalIgnoreCase))
        {
            return "Enter a valid email address.";
        }

        if (email.Length > 100)
        {
            return "Email must be 100 characters or fewer.";
        }

        return null;
    }

    private static bool IsValidName(string value)
    {
        string name = value.Trim();
        return name.Length > 0
            && name.Any(char.IsLetter)
            && name.All(character => char.IsLetter(character) || character is ' ' or '-' or '\'');
    }
}
