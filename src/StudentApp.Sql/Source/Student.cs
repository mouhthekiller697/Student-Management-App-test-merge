namespace StudentManagementSqlMode;

internal sealed record Student(
    int Id,
    string FirstName,
    string LastName,
    DateTime? BirthDate,
    string Address,
    string Email);
