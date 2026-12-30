# Student Management System

This repository contains two student-management modes and a Windows Forms linker:

- **File mode** stores student records in `data.txt`.
- **Database mode** stores records in PostgreSQL.
- **Linker** presents the mode-selection window and opens the selected mode in the same process.

## Build the combined application

The linker project includes the C# source files from both mode projects at compile time. Their namespaces are distinct (`StudentManagementFileMode` and `StudentManagementSqlMode`) so classes such as `Form1` can coexist in the same executable. The individual mode startup files are excluded from the linker build; the linker is the sole application entry point.

Open `src/Launcher/LINKER_SI.sln` in Visual Studio 2022 and build the **LINKER SI** project, or run:

```sh
dotnet build "src/Launcher/LINKER SI/LINKER SI.csproj" -c Release -p:EnableWindowsTargeting=true
```

To publish a self-contained, single-file Windows x64 executable:

```sh
dotnet publish "src/Launcher/LINKER SI/LINKER SI.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -p:EnableWindowsTargeting=true
```

The executable is written under `src/Launcher/LINKER SI/bin/Release/net8.0-windows/win-x64/publish/`. This bundles the app, .NET runtime, NuGet dependencies, and native libraries into one executable. Keep the published `data.txt` beside the executable: it is mutable file-mode data and is intentionally kept external to the executable. PostgreSQL must also be installed and running to use database mode.

## Choose a mode

Run the combined application. **Open File Mode** opens the text-file app. **Open Database Mode** asks for the linker access password (`1234` by default, configurable as `AccessPassword` in `src/Launcher/LINKER SI/Form1.cs`). This is only a UI access check; it is not the PostgreSQL password.

When a mode window is closed, the selection window reappears. Close that window to exit.

## Configure PostgreSQL

Follow the setup steps in [`src/StudentApp.Sql/README.md`](src/StudentApp.Sql/README.md) to create the database table and configure PostgreSQL credentials. The connection string is in `src/StudentApp.Sql/Source/StudentRepository.cs`; update it for your local PostgreSQL username, password, host, and database.

## Build an individual mode

The standalone projects remain available:

- File mode: `src/StudentApp.File/StudentManagementApp.sln`
- Database mode: `src/StudentApp.Sql/StudentManagementApp.sln`

Build and run either solution separately in Visual Studio 2022 when you only need one mode.
