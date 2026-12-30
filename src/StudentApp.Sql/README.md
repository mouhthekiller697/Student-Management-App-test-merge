# Student Management App

## Run the database

1. Install and start PostgreSQL.
2. Open **SQL Shell (psql)**.
3. Press **Enter** to accept the defaults for Server (`localhost`), Database (`postgres`), Port (`5432`), and Username (`postgres`).
4. Enter the PostgreSQL password. The app connection in `Source/StudentRepository.cs` uses `Password=123`, as in the teacher's example. If your PostgreSQL password is different, change `123` in that connection string to your password.
5. At the `postgres=#` prompt, open `database.sql`, copy its contents, paste them into SQL Shell, and press **Enter**. This creates the `student` table and inserts the sample students.
6. To check the records, run:

   ```sql
   SELECT * FROM student;
   ```

## Run the application

Open `StudentManagementApp.sln` in Visual Studio 2022 and run the `StudentManagementApp` project. The project already references Npgsql; Visual Studio restores it when the solution is opened.

The main form displays students from PostgreSQL. Use **Insert**, **Modify**, **Delete**, **Search**, and **Reset View** to manage and reload records.
