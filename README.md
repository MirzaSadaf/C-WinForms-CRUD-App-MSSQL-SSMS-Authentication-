# C# WinForms CRUD App - MSSQL SSMS Authentication

A Windows Forms application developed in **C#** that demonstrates CRUD (Create, Read, Update, Delete) operations using **Microsoft SQL Server** with **authentication and database connectivity**.

## Features

- User authentication / login system
- Create new records
- View existing records
- Update records
- Delete records
- Search and manage database records
- Microsoft SQL Server database integration
- SQL Server Management Studio (SSMS) support
- Windows Forms graphical user interface
- Input validation
- Database-based data storage

## Technologies Used

- **C#**
- **.NET Framework**
- **Windows Forms**
- **Microsoft SQL Server**
- **SQL Server Management Studio (SSMS)**
- **Visual Studio**

## Project Structure

The project contains the main Windows Forms screens, C# source files, database-related files, and Visual Studio project files.

Important project files include:

- `.sln` - Visual Studio solution file
- `.csproj` - C# project configuration
- `.cs` - C# source code
- `.Designer.cs` - Windows Forms designer code
- `.resx` - Windows Forms resources
- `.sql` - Database setup/scripts

## Database Setup

1. Install **Microsoft SQL Server** and **SQL Server Management Studio (SSMS)**.
2. Open the provided SQL database script.
3. Execute the script in SQL Server Management Studio.
4. Make sure the database is created successfully.
5. Check the application's database connection string.
6. Update the connection string if your SQL Server instance uses a different server name.

Example connection string:

```text
Server=.;Database=YourDatabaseName;Integrated Security=True;
```

## How to Run

1. Clone or download this repository.
2. Open the `.sln` file using **Visual Studio**.
3. Make sure the required .NET Framework is installed.
4. Set up the SQL Server database using the provided SQL script.
5. Configure the database connection.
6. Build the solution.
7. Run the application.

## CRUD Operations

The application demonstrates the four basic database operations:

| Operation | Description |
|---|---|
| Create | Adds a new record to the database |
| Read | Displays records from the database |
| Update | Modifies an existing record |
| Delete | Removes a record from the database |

## Authentication

The application includes an authentication system that allows users to log in before accessing the application's main functionality.

User credentials are checked against the database before access is granted.

## Database

The application uses **Microsoft SQL Server** as its database management system.

Database operations are performed through SQL queries and the C# database connection.

## Requirements

Before running the project, make sure you have:

- Visual Studio
- .NET Framework required by the project
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

## Purpose

This project was created to demonstrate how a **C# Windows Forms application** can communicate with a **Microsoft SQL Server database** while implementing authentication and CRUD functionality.

## Author

**Mirza Sadaf**

GitHub: [MirzaSadaf](https://github.com/MirzaSadaf)
