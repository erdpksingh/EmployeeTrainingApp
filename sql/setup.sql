USE [master];
GO

IF DB_ID(N'EmployeeTrainingDb') IS NULL
    CREATE DATABASE [EmployeeTrainingDb];
GO

USE [EmployeeTrainingDb];
GO

IF DB_NAME() <> N'EmployeeTrainingDb'
    THROW 50000, 'Select EmployeeTrainingDb before running this script.', 1;

SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE dbo.Departments (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);

-- One department can have many employees.
CREATE TABLE dbo.Employees (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    DepartmentId INT NOT NULL,
    CONSTRAINT FK_Employees_Departments
        FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(Id)
);

-- EmployeeId is both the primary key and the foreign key.
-- An employee can have zero or one profile.
CREATE TABLE dbo.EmployeeProfiles (
    EmployeeId INT PRIMARY KEY,
    EmergencyContactName NVARCHAR(100) NOT NULL,
    CONSTRAINT FK_EmployeeProfiles_Employees
        FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees(Id)
        ON DELETE CASCADE
);

CREATE TABLE dbo.Courses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(150) NOT NULL
);

-- An employee can take many courses, and vice versa.
CREATE TABLE dbo.Enrollments (
    EmployeeId INT NOT NULL,
    CourseId INT NOT NULL,
    EnrolledAtUtc DATETIME2 NOT NULL
        CONSTRAINT DF_Enrollments_EnrolledAtUtc DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Enrollments PRIMARY KEY (EmployeeId, CourseId),

    CONSTRAINT FK_Enrollments_Employees
        FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Enrollments_Courses
        FOREIGN KEY (CourseId) REFERENCES dbo.Courses(Id)
);

-- Sample data.
INSERT INTO dbo.Departments (Name) VALUES (N'IT'), (N'HR');

DECLARE @IT INT = (SELECT Id FROM dbo.Departments WHERE Name = N'IT');
DECLARE @HR INT = (SELECT Id FROM dbo.Departments WHERE Name = N'HR');

INSERT INTO dbo.Employees (Name, DepartmentId)
VALUES (N'Aarav', @IT), (N'Neha', @IT), (N'Meera', @HR);

INSERT INTO dbo.Courses (Title)
VALUES (N'SQL Fundamentals'), (N'API Development');

DECLARE @Aarav INT = (SELECT Id FROM dbo.Employees WHERE Name = N'Aarav');
DECLARE @Meera INT = (SELECT Id FROM dbo.Employees WHERE Name = N'Meera');
DECLARE @SQL INT = (SELECT Id FROM dbo.Courses WHERE Title = N'SQL Fundamentals');
DECLARE @API INT = (SELECT Id FROM dbo.Courses WHERE Title = N'API Development');

INSERT INTO dbo.EmployeeProfiles (EmployeeId, EmergencyContactName)
VALUES (@Aarav, N'Ravi');

INSERT INTO dbo.Enrollments (EmployeeId, CourseId)
VALUES (@Aarav, @SQL), (@Aarav, @API), (@Meera, @SQL);

COMMIT TRANSACTION;

-- Verify the original mock requirement: one row per IT employee.
SELECT e.Id AS EmployeeId,
       e.Name,
       d.Name AS DepartmentName,
       p.EmergencyContactName,
       COUNT(en.CourseId) AS CourseCount
FROM dbo.Employees AS e
JOIN dbo.Departments AS d ON d.Id = e.DepartmentId
LEFT JOIN dbo.EmployeeProfiles AS p ON p.EmployeeId = e.Id
LEFT JOIN dbo.Enrollments AS en ON en.EmployeeId = e.Id
WHERE d.Name = N'IT'
GROUP BY e.Id, e.Name, d.Name, p.EmergencyContactName
ORDER BY e.Name, e.Id;