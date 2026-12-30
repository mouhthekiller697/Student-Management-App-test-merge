# Student Management App

A C# Windows Forms application for managing student records stored in PostgreSQL. The app supports listing, inserting, modifying, deleting, searching, sorting, resetting the view, and exporting the currently displayed records as CSV.

## Requirements

- Windows with .NET 8 SDK and Visual Studio 2022 (or another Windows Forms-capable .NET environment).
- PostgreSQL server.
- Npgsql 10.0.4, restored automatically from the project file.

## Set up PostgreSQL

1. In `psql` or the PostgreSQL SQL Shell, create and connect to a database:

   ```sql
   CREATE DATABASE student_management;
   \connect student_management
   ```

2. Run the repository's `database.sql` script from `psql`:

   ```text
   \i 'C:/path/to/StudentManagementAppSQL/database.sql'
   ```

   It creates the `student` table defined in the lab sheet and seeds the sample students only when the table is empty. The SQL can be run again safely.
3. Configure the app's connection string in the `STUDENT_MANAGEMENT_DB` environment variable. For PowerShell, to set it for your Windows user:

   ```powershell
   [Environment]::SetEnvironmentVariable(
       "STUDENT_MANAGEMENT_DB",
       "Host=localhost;Port=5432;Database=student_management;Username=postgres;Password=your_password",
       "User")
   ```

   Restart Visual Studio after setting the variable. Do not commit real database passwords to the repository.

## Run

Open `StudentManagementApp.sln` in Visual Studio 2022, restore NuGet packages, and run the `StudentManagementApp` project. The main form connects to PostgreSQL and loads the students when it starts.

## Use

- **Insert** creates a student; PostgreSQL assigns the ID.
- **Modify** updates a selected student's details. Its ID is shown read-only.
- **Delete** removes the selected student after confirmation.
- **Search** matches first name, last name, or email without regard to case; surrounding search spaces are ignored.
- **Sort by** orders records by student ID, last name, or birth date.
- **Reset View** clears the search and sorting and reloads every student.
- **Export** writes the records currently visible in the grid to a CSV file.
- **Undo** on the modify form restores the values from when that form was opened.

All database queries use parameters. Insert and modify validate names, birth dates (age 17–30), addresses, and email addresses before saving.
