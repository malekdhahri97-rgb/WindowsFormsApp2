using System;
using System.Data.SqlClient;

namespace WindowsFormsApp2.Helpers
{
    /// <summary>
    /// Sprint 1 - creates the database, the tables of the MLD (Student, Category, Club) and some demo data
    /// the first time the application starts. Each teammate gets his own local copy of the database.
    /// </summary>
    public static class DbInit
    {
        static readonly string[] Schema = new string[]
        {
            @"CREATE TABLE dbo.Student (
    StudentId    INT IDENTITY(1,1) CONSTRAINT PK_Student PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(150) NOT NULL CONSTRAINT UQ_Student_Email UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    [Role]       NVARCHAR(20)  NOT NULL CONSTRAINT CK_Student_Role CHECK ([Role] IN ('Student','Manager','Admin')),
    IsActive     BIT NOT NULL CONSTRAINT DF_Student_IsActive DEFAULT 1,
    CreatedAt    DATETIME2 NOT NULL CONSTRAINT DF_Student_CreatedAt DEFAULT SYSDATETIME()
)",
            @"CREATE TABLE dbo.Category (
    CategoryId INT IDENTITY(1,1) CONSTRAINT PK_Category PRIMARY KEY,
    Name       NVARCHAR(60) NOT NULL CONSTRAINT UQ_Category_Name UNIQUE
)",
            @"CREATE TABLE dbo.Club (
    ClubId        INT IDENTITY(1,1) CONSTRAINT PK_Club PRIMARY KEY,
    Name          NVARCHAR(100) NOT NULL CONSTRAINT UQ_Club_Name UNIQUE,
    Description   NVARCHAR(1000) NOT NULL,
    LogoPath      NVARCHAR(255) NULL,
    CategoryId    INT NOT NULL CONSTRAINT FK_Club_Category REFERENCES dbo.Category(CategoryId),
    ManagerId     INT NULL CONSTRAINT FK_Club_Manager REFERENCES dbo.Student(StudentId),
    Status        NVARCHAR(20) NOT NULL CONSTRAINT DF_Club_Status DEFAULT 'Pending'
                  CONSTRAINT CK_Club_Status CHECK (Status IN ('Pending','Approved','Rejected','Suspended')),
    CreatedAt     DATETIME2 NOT NULL CONSTRAINT DF_Club_CreatedAt DEFAULT SYSDATETIME(),
    ReviewComment NVARCHAR(500) NULL
)"
        };

        public static void EnsureCreated()
        {
            using (var cn = new SqlConnection(Db.MasterConnectionString))
            {
                cn.Open();
                using (var cmd = new SqlCommand("IF DB_ID(N'" + Db.DatabaseName + "') IS NULL CREATE DATABASE [" + Db.DatabaseName + "]", cn))
                    cmd.ExecuteNonQuery();
            }

            // Database created by the previous version of the project (table AppUser): rebuild it with the MLD names.
            if (Db.ScalarInt("SELECT COUNT(*) FROM sys.tables WHERE name = 'AppUser'") > 0)
                RecreateDatabase();

            if (Db.ScalarInt("SELECT COUNT(*) FROM sys.tables WHERE name = 'Student'") == 0)
            {
                foreach (string statement in Schema) Db.Exec(statement);
            }

            Seed();
        }

        static void RecreateDatabase()
        {
            SqlConnection.ClearAllPools();
            using (var cn = new SqlConnection(Db.MasterConnectionString))
            {
                cn.Open();
                string name = "[" + Db.DatabaseName + "]";
                using (var cmd = new SqlCommand("ALTER DATABASE " + name + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE " + name + "; CREATE DATABASE " + name + ";", cn))
                    cmd.ExecuteNonQuery();
            }
            SqlConnection.ClearAllPools();
        }

        static int AddStudent(string name, string email, string password, string role)
        {
            Db.Exec("INSERT INTO dbo.Student(FullName, Email, PasswordHash, [Role]) VALUES(@n, @e, @h, @r)",
                Db.P("@n", name), Db.P("@e", email), Db.P("@h", PasswordHasher.Hash(password)), Db.P("@r", role));
            return Db.ScalarInt("SELECT StudentId FROM dbo.Student WHERE Email = @e", Db.P("@e", email));
        }

        static void AddClub(string name, string description, string category, int managerId, string status)
        {
            Db.Exec("INSERT INTO dbo.Club(Name, Description, CategoryId, ManagerId, Status) " +
                    "VALUES(@n, @d, (SELECT CategoryId FROM dbo.Category WHERE Name = @c), @m, @s)",
                Db.P("@n", name), Db.P("@d", description), Db.P("@c", category), Db.P("@m", managerId), Db.P("@s", status));
        }

        static void Seed()
        {
            Db.Exec("UPDATE dbo.Student SET Email = REPLACE(Email, '@univ.tn', '@itbs.tn') WHERE Email LIKE '%@univ.tn'");
            if (Db.ScalarInt("SELECT COUNT(*) FROM dbo.Category") == 0)
            {
                string[] categories = { "Technology", "Sports", "Arts & Culture", "Science", "Humanitarian" };
                foreach (string c in categories)
                    Db.Exec("INSERT INTO dbo.Category(Name) VALUES(@n)", Db.P("@n", c));
            }

            if (Db.ScalarInt("SELECT COUNT(*) FROM dbo.Student") == 0)
            {
                // Demo accounts (see README)
                AddStudent("Administrator", "admin@itbs.tn", "Admin123!", "Admin");
                int manager1 = AddStudent("Demo Manager", "manager@itbs.tn", "Manager123!", "Manager");
                AddStudent("Second Manager", "manager2@itbs.tn", "Manager123!", "Manager");
                AddStudent("Demo Student", "student@itbs.tn", "Student123!", "Student");

                AddClub("Robotics Club",
                    "Build and program robots, prepare for national competitions and share your passion for electronics.",
                    "Technology", manager1, "Approved");
                AddClub("Photography Club",
                    "Learn photography, organise exhibitions and photo walks around the campus.",
                    "Arts & Culture", manager1, "Pending");
            }
        }
    }
}
