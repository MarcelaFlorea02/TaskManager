# TaskManager

TaskManager is a Windows desktop application for managing daily tasks. It uses Windows Forms and a SQL Server database to store tasks and categories.

## Features

- View tasks with their title, description, category, due date, and completion status.
- Add and delete tasks.
- Edit a task in the dashboard and mark it as completed.
- Store tasks and categories in SQL Server. The database script includes sample categories and tasks.

## Prerequisites

- Windows.
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- A running SQL Server instance, such as SQL Server Express, and a tool such as SQL Server Management Studio (SSMS).
- Visual Studio with .NET desktop development support, if you prefer running from the IDE.

## Run locally

1. Clone the repository and open it in a terminal or Visual Studio.
2. In SSMS, connect to your SQL Server instance and open `DatabaseScripts.sql`. Run the `create database TaskManager` statement first. Select the new `TaskManager` database in the database selector, then run the remaining statements to create and populate the tables.
3. Copy the example configuration file:

   ```powershell
   Copy-Item TaskManager\appsettings.example.json TaskManager\appsettings.local.json
   ```

4. Edit `TaskManager\appsettings.local.json` and set `ConnectionString` to match your SQL Server instance. For example, with Windows authentication:

   ```json
   {
	 "ConnectionString": "Server=localhost\\\\SQLEXPRESS;Database=TaskManager;Trusted_Connection=true;TrustServerCertificate=true;"
   }
   ```

   Replace `localhost\\SQLEXPRESS` with your server and instance name. Backslashes in JSON strings must be escaped as `\\`. Ensure your Windows account has access to the database. `TrustServerCertificate=true` bypasses certificate validation; use an appropriate trusted certificate configuration outside local development.
5. From the repository root, run:

   ```powershell
   dotnet run --project TaskManager\TaskManager.csproj
   ```

   Alternatively, open `TaskManager.slnx` in Visual Studio and run the project. From the welcome screen, open the dashboard to manage tasks. To save edits, select the edited row and click **Edit**.

The local configuration is ignored by Git and copied to the build output. Restart the application after changing it. It is also copied to publish output, so treat published files as sensitive and never commit credentials.

For more details about the design, see `Documentation\solution_design.md`.
