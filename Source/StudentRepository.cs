using Npgsql;
using System.Text.RegularExpressions;

namespace StudentManagementApp;

internal sealed class StudentRepository
{
    private const string SelectColumns = "id, first_name, last_name, birthdate, address, email";

    private static readonly IReadOnlyDictionary<string, string> SortColumns =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["StudentID"] = "id",
            ["LastName"] = "last_name",
            ["BirthDate"] = "birthdate"
        };

    private static NpgsqlConnection OpenConnection()
    {
        string? connectionString = Environment.GetEnvironmentVariable("STUDENT_MANAGEMENT_DB");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set the STUDENT_MANAGEMENT_DB environment variable to your PostgreSQL connection string.");
        }

        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    internal List<Student> GetStudents(string? searchTerm = null, string? sortBy = null)
    {
        string sql = $"SELECT {SelectColumns} FROM student";
        bool hasSearch = !string.IsNullOrWhiteSpace(searchTerm);
        if (hasSearch)
        {
            sql += """
                 WHERE regexp_replace(btrim(first_name), '[[:space:]]+', ' ', 'g') ILIKE @search
                    OR regexp_replace(btrim(last_name), '[[:space:]]+', ' ', 'g') ILIKE @search
                    OR btrim(email) ILIKE @search
                """;
        }

        if (sortBy is not null && SortColumns.TryGetValue(sortBy, out string? sortColumn))
        {
            sql += $" ORDER BY {sortColumn} ASC, id ASC";
        }
        else
        {
            sql += " ORDER BY id ASC";
        }

        using NpgsqlConnection connection = OpenConnection();
        using var command = new NpgsqlCommand(sql, connection);
        if (hasSearch)
        {
            string normalizedTerm = Regex.Replace(searchTerm!.Trim(), @"\s+", " ");
            command.Parameters.AddWithValue("search", $"%{normalizedTerm}%");
        }

        using NpgsqlDataReader reader = command.ExecuteReader();
        var students = new List<Student>();
        while (reader.Read())
        {
            students.Add(new Student(
                reader.GetInt32(0),
                reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetDateTime(3),
                reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                reader.IsDBNull(5) ? string.Empty : reader.GetString(5)));
        }

        return students;
    }

    internal void AddStudent(string firstName, string lastName, DateTime birthDate, string address, string email)
    {
        const string sql = """
            INSERT INTO student (first_name, last_name, birthdate, address, email)
            VALUES (@first_name, @last_name, @birthdate, @address, @email)
            """;

        using NpgsqlConnection connection = OpenConnection();
        using var command = new NpgsqlCommand(sql, connection);
        AddStudentParameters(command, firstName, lastName, birthDate, address, email);
        command.ExecuteNonQuery();
    }

    internal void UpdateStudent(int id, string firstName, string lastName, DateTime birthDate, string address, string email)
    {
        const string sql = """
            UPDATE student
            SET first_name = @first_name,
                last_name = @last_name,
                birthdate = @birthdate,
                address = @address,
                email = @email
            WHERE id = @id
            """;

        using NpgsqlConnection connection = OpenConnection();
        using var command = new NpgsqlCommand(sql, connection);
        AddStudentParameters(command, firstName, lastName, birthDate, address, email);
        command.Parameters.AddWithValue("id", id);
        if (command.ExecuteNonQuery() == 0)
        {
            throw new InvalidOperationException("The selected student no longer exists.");
        }
    }

    internal void DeleteStudent(int id)
    {
        using NpgsqlConnection connection = OpenConnection();
        using var command = new NpgsqlCommand("DELETE FROM student WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        if (command.ExecuteNonQuery() == 0)
        {
            throw new InvalidOperationException("The selected student no longer exists.");
        }
    }

    private static void AddStudentParameters(
        NpgsqlCommand command,
        string firstName,
        string lastName,
        DateTime birthDate,
        string address,
        string email)
    {
        command.Parameters.AddWithValue("first_name", firstName);
        command.Parameters.AddWithValue("last_name", lastName);
        command.Parameters.AddWithValue("birthdate", NpgsqlTypes.NpgsqlDbType.Date, birthDate.Date);
        command.Parameters.AddWithValue("address", address);
        command.Parameters.AddWithValue("email", email);
    }
}
