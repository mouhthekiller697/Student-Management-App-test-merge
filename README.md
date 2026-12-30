# Student Management App

A Windows Forms student manager that stores records in PostgreSQL. It supports listing, inserting, modifying, deleting, searching, sorting, resetting the view, and exporting the displayed students to CSV.

## Requirements

- Windows, Visual Studio 2022, and the .NET 8 SDK.
- PostgreSQL installed and running.
- Npgsql is restored automatically from the project; no separate package installation is needed.

## 1. Start PostgreSQL and create the database

Install PostgreSQL if needed. The Windows installer normally starts the PostgreSQL server as a service. If it is stopped, open **Services** from the Start menu and start the service named `postgresql-x64-...`.

Open **SQL Shell (psql)** from the Start menu. At the prompts, use the local server settings (press Enter to accept each default):

```text
Server [localhost]:
Database [postgres]:
Port [5432]:
Username [postgres]:
Password for user postgres:
```

Enter the password you chose when installing PostgreSQL. At the `postgres=#` prompt, create the app database and connect to it:

```sql
CREATE DATABASE student_management;
\connect student_management
```

## 2. Create and seed the student table

In SQL Shell, run the `database.sql` script from this repository. Replace the example path with the actual location where you saved the repository. Use forward slashes in the path:

```text
\i 'C:/path/to/StudentManagementAppSQL/database.sql'
```

The script creates the `student` table using the lab sheet's schema and inserts its sample students if the table is empty. Check that the setup worked:

```sql
SELECT * FROM student;
```

## 3. Configure and run the application

The app reads its PostgreSQL connection string from the `STUDENT_MANAGEMENT_DB` environment variable. In PowerShell, replace `your_password` with the PostgreSQL password you set during installation:

```powershell
setx STUDENT_MANAGEMENT_DB "Host=localhost;Port=5432;Database=student_management;Username=postgres;Password=your_password"
```

Close and reopen Visual Studio so it receives the new environment variable. Open `StudentManagementApp.sln`, let Visual Studio restore NuGet packages, then run the `StudentManagementApp` project. The main form connects to PostgreSQL and loads the students on startup.

Do not put a real database password in source files or commit it to the repository.

## Using the application

- **Insert** adds a student; PostgreSQL assigns the ID.
- **Modify** updates a selected student's details. The ID cannot be changed.
- **Delete** removes the selected student after confirmation.
- **Search** finds first names, last names, or emails, ignoring case and extra spaces.
- **Sort by** orders records by student ID, last name, or birth date.
- **Reset View** clears the search and sorting and reloads all students.
- **Export** saves the students currently visible in the grid as CSV.
- **Undo** on the modify form restores that student's values from when the form opened.

Names, birth dates (age 17–30), addresses, and email addresses are validated before insert or update.
