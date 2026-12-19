# E-Library Management System (SMELEB)

A Windows desktop application for managing a digital library: adding and browsing books, registering students, lending and returning books, and generating lending / return reports.

Built with **C# and Windows Forms (.NET 8)** on top of a **SQL Server** database, as a university project for the *Object-Oriented Programming* course at the University of Gjilan "Kadri Zeka" (Faculty of Computer Science, 2025).

> **Author:** Lorika Hajdari

## Features

- Login screen (default demo user: `Admin` / `123456`)
- Add books (title, author, age group, type, publisher, price)
- Browse and search books by title
- Register students and look them up by personal number
- Lend a book to a student and return it
- Lending report and return report
- All data stored in SQL Server, with stored procedures for the main operations

## Screenshots

![Login](screenshots/01-login.png)

*Login screen*

![Main menu](screenshots/02-menu.png)

*Main menu — all modules open inside the main window*

| Add book | Browse books | Add student |
|----------|--------------|-------------|
| ![Shto Libër](screenshots/03-shto-libra.png) | ![Shfleto Libër](screenshots/04-shfleto-libra.png) | ![Shto Studentë](screenshots/05-shto-student.png) |

| View students | Lend book | Return book |
|----------------|-----------|-------------|
| ![Shfaq Studentë](screenshots/06-shfaq-student.png) | ![Huazo Libër](screenshots/07-huazo-libra.png) | ![Kthe Libër](screenshots/08-kthe-libra.png) |

| Lending report | Return report |
|-----------------|---------------|
| ![Raport Huazimi](screenshots/09-raport-huazimi.png) | ![Raport Kthimi](screenshots/10-raport-kthimi.png) |

## Tech stack

| Area | Technology |
|------|------------|
| Language | C# |
| UI | Windows Forms |
| Framework | .NET 8 (Windows Desktop) |
| Database | Microsoft SQL Server (T-SQL, stored procedures) |
| Data access | ADO.NET (`System.Data.SqlClient`) |

## OOP concepts used

The project applies the main object-oriented principles: encapsulation, inheritance (every form derives from `Form`), polymorphism and abstraction. Each screen is its own class with a clear responsibility: `Form1` (login), `ShtoLibra`, `ShfletoLibra`, `ShtoStudente`, `ShfaqStudente`, `HuazoLibra`, `KtheLibra`, `RaportHuazimi`, `RaportKthimi`.

## How to run

**Requirements:** Windows, [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) (or Visual Studio 2022 with the .NET desktop workload), SQL Server (Express is enough) and SQL Server Management Studio.

1. **Create the database.** Open `Elibrary.sql` in SSMS and run it. It creates the `library` database with fictional demo data.
2. **Set the connection string.** In the app's configuration file (`App.config` in the project, or `ELibrary1.dll.config` next to the exe), replace `YOUR_SERVER_NAME` with your SQL Server instance, e.g. `.\SQLEXPRESS`:
   ```xml
   <add name="ELibraryDB"
        connectionString="Server=YOUR_SERVER_NAME;Database=library;Trusted_Connection=True;TrustServerCertificate=True;"
        providerName="System.Data.SqlClient" />
   ```
3. **Run** the project from Visual Studio (F5), or start `ELibrary1.exe`.
4. Log in with `Admin` / `123456`.

## Known limitations / ideas for improvement

- Passwords in the `Login` table are stored as plain text (fine for a demo, not for production). Next step: salted password hashing.
- Windows-only desktop UI; a next step would be exposing the same data through an ASP.NET Core Web API.
- No automated tests yet; adding xUnit tests for the data-access logic is planned.

## Author

- Lorika Hajdari

*University project, 2025. The sample data in this repository is fictional.*
