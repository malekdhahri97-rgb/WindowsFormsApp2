-- University Clubs - Sprint 1 schema (same names as the MLD; the application creates it automatically on first start)
IF DB_ID(N'UniversityClubs') IS NULL CREATE DATABASE UniversityClubs;
GO
USE UniversityClubs;
GO

-- Student: every person who logs in (Role = Student, Manager or Admin)
CREATE TABLE dbo.Student (
    StudentId    INT IDENTITY(1,1) CONSTRAINT PK_Student PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(150) NOT NULL CONSTRAINT UQ_Student_Email UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    [Role]       NVARCHAR(20)  NOT NULL CONSTRAINT CK_Student_Role CHECK ([Role] IN ('Student','Manager','Admin')),
    IsActive     BIT NOT NULL CONSTRAINT DF_Student_IsActive DEFAULT 1,
    CreatedAt    DATETIME2 NOT NULL CONSTRAINT DF_Student_CreatedAt DEFAULT SYSDATETIME()
);
GO

CREATE TABLE dbo.Category (
    CategoryId INT IDENTITY(1,1) CONSTRAINT PK_Category PRIMARY KEY,
    Name       NVARCHAR(60) NOT NULL CONSTRAINT UQ_Category_Name UNIQUE
);
GO

CREATE TABLE dbo.Club (
    ClubId        INT IDENTITY(1,1) CONSTRAINT PK_Club PRIMARY KEY,
    Name          NVARCHAR(100) NOT NULL CONSTRAINT UQ_Club_Name UNIQUE,
    Description   NVARCHAR(1000) NOT NULL,
    LogoPath      NVARCHAR(255) NULL,
    CategoryId    INT NOT NULL CONSTRAINT FK_Club_Category REFERENCES dbo.Category(CategoryId),
    ManagerId     INT NULL CONSTRAINT FK_Club_Manager REFERENCES dbo.Student(StudentId),   -- NULL = no manager (US9)
    Status        NVARCHAR(20) NOT NULL CONSTRAINT DF_Club_Status DEFAULT 'Pending'
                  CONSTRAINT CK_Club_Status CHECK (Status IN ('Pending','Approved','Rejected','Suspended')),
    CreatedAt     DATETIME2 NOT NULL CONSTRAINT DF_Club_CreatedAt DEFAULT SYSDATETIME(),
    ReviewComment NVARCHAR(500) NULL                                                        -- administrator's comment (US7)
);
GO

INSERT INTO dbo.Category(Name) VALUES (N'Technology'),(N'Sports'),(N'Arts & Culture'),(N'Science'),(N'Humanitarian');
GO
