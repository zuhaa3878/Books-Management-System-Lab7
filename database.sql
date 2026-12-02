-- Book Manager (SMT Lab 07) - database script
-- Run this script in SQL Server / LocalDB before running the application.

CREATE DATABASE LibraryManagementDB;
GO

USE LibraryManagementDB;
GO

CREATE TABLE dbo.books
(
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(60)  NOT NULL,
    Author      NVARCHAR(60)  NOT NULL,
    Publisher   NVARCHAR(60)  NULL,
    Category    NVARCHAR(40)  NULL,
    Description NVARCHAR(200) NULL,
    Pages       INT     NOT NULL DEFAULT 100,
    Status      NVARCHAR(20)  NOT NULL DEFAULT 'Available'
);
GO

INSERT INTO dbo.books (Title, Author, Publisher, Category, Description, Pages, Status)
VALUES
('Harry Potter and the Philosopher''s Stone', 'J.K. Rowling', 'Bloomsbury', 'Fantasy', 'A young boy discovers that he is a wizard.', 223, 'Available'),
('The Hobbit', 'J.R.R. Tolkien', 'HarperCollins', 'Fantasy', 'Bilbo Baggins joins a quest for a hidden treasure.', 310, 'Available'),
('Pride and Prejudice', 'Jane Austen', 'Penguin Classics', 'Classic', 'A classic novel about love, family and society.', 432, 'Issued'),
('The Da Vinci Code', 'Dan Brown', 'Corgi Books', 'Thriller', 'A mystery thriller about an old secret society.', 454, 'Available'),
('Wings of Fire', 'A.P.J. Abdul Kalam', 'Universities Press', 'Biography', 'Autobiography of Dr A.P.J. Abdul Kalam.', 180, 'Reserved');
GO
