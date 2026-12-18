# TaskManager - Solution Design

## 1. Project Overview

**Project Name:** TaskManager

**Objective:** A desktop application where the user can manage daily tasks - CRUD Application

### Core Functions:
- Add Tasks
- View Tasks
- Edit Tasks
- Delete Tasks
- Mark as Completed
- Search
- Filter by Status

---

## 2. UI Design

**Number of Screens:** 3

### Screen 1 - Welcome
Entry screen that introduces the application and provides access to the task dashboard

### Screen 2 - Dashboard
Main interface for viewing and managing all tasks

### Screen 3 - Add Task
Form for creating new tasks

---

## 3. Database Design

![TaskManager Database Diagram](./dbdiagram.png)

---

## 4. Backend Design

### Local database configuration

1. Use `DatabaseScripts.sql` to create the database; select the new `TaskManager` database before running the remaining table and seed statements.
2. Copy `TaskManager\appsettings.example.json` to `TaskManager\appsettings.local.json` and set `ConnectionString` for your SQL Server instance. Escape backslashes as `\\` in JSON.
3. Build and run the application. The local file is copied to the build output and read from the application directory. Restart the application after changing it.

`appsettings.local.json` is ignored by Git. It is also copied to publish output, so treat published files as sensitive and configure the target environment appropriately. Never commit credentials.

---

## 5. Development Roadmap

| Step | Phase | Description |
|------|-------|-------------|
| 1 | UI Design | Create wireframes in Miro or similar tool |
| 2 | Database Design | Set up schema in SQL Server Management Studio (SSMS) |
| 3 | Solution Setup | Initialize Git repository and Visual Studio project |
| 4 | Development | Implement Windows Forms UI and backend logic |
| 5 | Testing | Execute test cases and validate functionality |