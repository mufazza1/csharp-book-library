-- Creates the Library database and its tables in SQL Server LocalDB.
-- Run with:
--   sqlcmd -S "(localdb)\MSSQLLocalDB" -i CreateLibrary.sql

IF DB_ID('Library') IS NULL
BEGIN
    CREATE DATABASE Library;
END
GO

USE Library;
GO

-- One row per book.
IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        Title           NVARCHAR(200) NOT NULL,
        Publisher       NVARCHAR(200) NULL,
        PublicationYear INT NULL
    );
END
GO

-- One row per author, linked to a book (a book can have several authors).
IF OBJECT_ID('dbo.Authors', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Authors
    (
        Id     INT IDENTITY(1,1) PRIMARY KEY,
        BookId INT NOT NULL,
        Name   NVARCHAR(200) NOT NULL,
        CONSTRAINT FK_Authors_Books FOREIGN KEY (BookId)
            REFERENCES dbo.Books(Id) ON DELETE CASCADE
    );
END
GO
