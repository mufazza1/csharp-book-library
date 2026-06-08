# 📚 Book Library

A small, clean **C# console application** that manages a library of books and their authors, backed by a **SQL Server** database. It demonstrates the fundamentals of building a data-driven .NET app: a domain model, a repository layer for database access, parameterized SQL queries, transactions, and a simple search feature.

<p align="left">
  <img alt="C#" src="https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white" />
  <img alt=".NET Framework" src="https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white" />
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white" />
  <img alt="License: MIT" src="https://img.shields.io/badge/License-MIT-green.svg" />
</p>

---

## ✨ Overview

When the app starts, it connects to a SQL Server database called **`Library`**. On the very first run (when the database is empty) it **seeds** a few sample books. On every run after that, it loads all books **from the database**, prints them, and lets you **search** by a keyword that matches any field (author, title, publisher, or year).

The project keeps a clean separation of concerns:

- **`Book`** — the domain model (a book and its list of authors).
- **`BookRepository`** — all database access (count, insert, read), isolated in one place.
- **`Program`** — the console UI: seeding, listing, and searching.

---

## 🚀 Features

- **SQL Server persistence** — books and authors are stored in a relational database, not just in memory.
- **One-to-many relationship** — a book can have multiple authors (`Books` ↔ `Authors`).
- **Safe data access** — parameterized queries (no SQL injection) and a transaction when inserting a book together with its authors.
- **Automatic seeding** — sample data is inserted only once, on first run.
- **Keyword search** — case-insensitive substring matching across title, authors, publisher, and publication year.
- **Config-driven connection** — the database connection string lives in `App.config`, not hard-coded.

---

## 🛠️ Tech Stack

| Area        | Technology                                  |
|-------------|---------------------------------------------|
| Language    | C# (.NET Framework 4.7.2)                    |
| Database    | Microsoft SQL Server (LocalDB)              |
| Data access | ADO.NET (`System.Data.SqlClient`)           |
| Config      | `System.Configuration` (`App.config`)       |

---

## 📂 Project Structure

```
csharp-book-library/
├── Book.cs                     # Domain model: a book and its authors
├── BookRepository.cs           # Data access layer (CRUD against SQL Server)
├── Program.cs                  # Entry point: seed, list, and search
├── App.config                  # Connection string ("LibraryDb")
├── Database/
│   └── CreateLibrary.sql       # Script to create the database and tables
├── ConsoleApp1.sln
├── ConsoleApp1.csproj
└── README.md
```

---

## 🗄️ Database Schema

Two tables with a one-to-many relationship (one book → many authors):

```
┌──────────────────────┐          ┌──────────────────────┐
│        Books         │          │       Authors        │
├──────────────────────┤          ├──────────────────────┤
│ Id (PK)              │◄────────┐│ Id (PK)              │
│ Title               │         ││ BookId (FK) ─────────┘
│ Publisher           │         ││ Name                 │
│ PublicationYear     │         │└──────────────────────┘
└──────────────────────┘         │
                                  └─ ON DELETE CASCADE
```

The full script lives in [`Database/CreateLibrary.sql`](Database/CreateLibrary.sql).

---

## ⚙️ Getting Started

### Prerequisites

- [Visual Studio 2022](https://visualstudio.microsoft.com/) (or MSBuild) with the **.NET desktop development** workload
- **SQL Server LocalDB** (installed with Visual Studio, or via the SQL Server Express installer)
- The `sqlcmd` command-line tool (ships with SQL Server / the SQL command-line utilities)

### 1. Clone the repository

```bash
git clone https://github.com/mufazza1/csharp-book-library.git
cd csharp-book-library
```

### 2. Create the database

Run the SQL script once to create the `Library` database and its tables:

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "Database/CreateLibrary.sql"
```

### 3. Check the connection string

The connection string is defined in **`App.config`** and points at LocalDB by default:

```xml
<connectionStrings>
  <add name="LibraryDb"
       connectionString="Server=(localdb)\MSSQLLocalDB;Database=Library;Integrated Security=true;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

If you use a different SQL Server instance, update the `Server=` value here.

### 4. Build and run

Open `ConsoleApp1.sln` in Visual Studio and press **F5**, or from the command line:

```bash
msbuild ConsoleApp1.sln /p:Configuration=Debug
bin\Debug\ConsoleApp1.exe
```

---

## 💻 Example

```
Database is empty. Seeding books into SQL...
---- All Books (from SQL database) -----
Book:
 Authors: Brian Jense
 Title: Texts from Denmark
 Publisher: Gyldendal
 PublicationYear: 2001
Book:
 Authors: Peter Jensen, Hans Andersen
 Title: Stories from abroad
 Publisher: Borgen
 PublicationYear: 2012
Book:
 Authors: Eshmat Toshmat, Ahmad Toga
 Title: Interview from Uzb
 Publisher: UzNashr
 PublicationYear: 1995

Enter a keyword:
Jensen
---- Books Found -----
Book:
 Authors: Peter Jensen, Hans Andersen
 Title: Stories from abroad
 Publisher: Borgen
 PublicationYear: 2012
```

---

## 🔮 Possible Improvements

- Add full CRUD from the console (update and delete books).
- Move from ADO.NET to **Entity Framework** for the data layer.
- Add unit tests for the repository and search logic.
- Migrate to a modern **.NET (8/9)** project format.

---

## 📄 License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.
