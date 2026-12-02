# Books Management System - Lab 07

**Student:** Zoha Irfan (25-ST-058)
**Class:** BS Software Engineering (3rd Semester, B), PTUT Lahore
**Course:** Software Modeling Technologies (LAB)
**Submitted to:** Sir Umar Hayat

## About this project
This is my Lab 07 project for the SMT course. It is a small library record system
built with **ASP.NET Core Razor Pages**. All database work is done with
**ADO.NET (Microsoft.Data.SqlClient)** directly inside the page models, and the
data is stored in a SQL Server database.

## Features
- List all books on the home page of the Books section
- Add a new book with validation
- Edit and delete existing books
- Search books by title or author
- Each book record keeps title, author, publisher, category, description, number of pages and status

## How to run
1. Run `database.sql` in SQL Server / LocalDB to create the database and sample data.
2. Open the `BookManager` project and run it with `dotnet run`.
3. Open the Books page from the menu.

## Database
- Database name: `LibraryManagementDB`
- Table: `dbo.books`
- Connection string is saved in `appsettings.json` with the name `DefaultConnection`.
