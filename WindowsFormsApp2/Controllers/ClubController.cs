using System;
using System.Collections.Generic;
using System.Data;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Controllers
{
    /// <summary>
    /// Sprint 1 - US2 view the club list, US3 search and filter, US4 club details (Student),
    /// US5 create a club and US6 edit club information (Club Manager).
    /// The administrator's actions (US7, US8, US9) are in AdminController.
    /// </summary>
    public static class ClubController
    {
        public static List<Category> GetCategories()
        {
            var list = new List<Category>();
            foreach (DataRow r in Db.Query("SELECT CategoryId, Name FROM dbo.Category ORDER BY Name").Rows)
                list.Add(new Category { CategoryId = (int)r["CategoryId"], Name = (string)r["Name"] });
            return list;
        }

        // ---------- US2 + US3: approved clubs, optional keyword and category ----------
        public static DataTable GetApproved(string search, int categoryId)
        {
            return Db.Query(
                @"SELECT c.ClubId AS Id, c.Name, cat.Name AS Category, ISNULL(m.FullName, '-') AS Manager, c.Description
                  FROM dbo.Club c
                  JOIN dbo.Category cat ON cat.CategoryId = c.CategoryId
                  LEFT JOIN dbo.Student m ON m.StudentId = c.ManagerId
                  WHERE c.Status = 'Approved'
                    AND (@cat = 0 OR c.CategoryId = @cat)
                    AND (@s = '' OR c.Name LIKE '%' + @s + '%' OR c.Description LIKE '%' + @s + '%')
                  ORDER BY c.Name",
                Db.P("@cat", categoryId), Db.P("@s", (search ?? "").Trim()));
        }

        // ---------- US4: one club with all its information ----------
        public static Club GetById(int clubId)
        {
            DataTable dt = Db.Query(
                @"SELECT c.ClubId, c.Name, c.Description, c.LogoPath, c.CategoryId, c.ManagerId, c.Status, c.CreatedAt, c.ReviewComment,
                         cat.Name AS CategoryName, m.FullName AS ManagerName
                  FROM dbo.Club c
                  JOIN dbo.Category cat ON cat.CategoryId = c.CategoryId
                  LEFT JOIN dbo.Student m ON m.StudentId = c.ManagerId
                  WHERE c.ClubId = @id", Db.P("@id", clubId));
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new Club
            {
                ClubId = (int)r["ClubId"],
                Name = (string)r["Name"],
                Description = (string)r["Description"],
                LogoPath = r["LogoPath"] == DBNull.Value ? null : (string)r["LogoPath"],
                CategoryId = (int)r["CategoryId"],
                ManagerId = r["ManagerId"] == DBNull.Value ? (int?)null : (int)r["ManagerId"],
                Status = (string)r["Status"],
                CreatedAt = (DateTime)r["CreatedAt"],
                ReviewComment = r["ReviewComment"] == DBNull.Value ? null : (string)r["ReviewComment"],
                CategoryName = (string)r["CategoryName"],
                ManagerName = r["ManagerName"] == DBNull.Value ? null : (string)r["ManagerName"]
            };
        }

        // ---------- manager: my clubs ----------
        public static DataTable GetByManager(int managerId)
        {
            return Db.Query(
                @"SELECT c.ClubId AS Id, c.Name, cat.Name AS Category, c.Status,
                         CONVERT(VARCHAR(16), c.CreatedAt, 120) AS Created, ISNULL(c.ReviewComment, '') AS [Administrator comment]
                  FROM dbo.Club c JOIN dbo.Category cat ON cat.CategoryId = c.CategoryId
                  WHERE c.ManagerId = @m ORDER BY c.CreatedAt DESC", Db.P("@m", managerId));
        }

        /// <summary>Validation rules shared by US5 (create), US6 (edit) and US8 (administrator edit).</summary>
        public static string Validate(Club c)
        {
            if (string.IsNullOrWhiteSpace(c.Name)) return "The club name is required.";
            if (c.Name.Length > 100) return "The club name is too long (100 characters maximum).";
            if (string.IsNullOrWhiteSpace(c.Description)) return "The description is required.";
            if (c.Description.Length > 1000) return "The description is too long (1000 characters maximum).";
            if (c.CategoryId <= 0) return "Please choose a category.";
            return null;
        }

        /// <summary>US5 - validate, link the club to its manager, save it with the status Pending (= submitted to the administrator).</summary>
        public static string Create(Club c)
        {
            c.Name = (c.Name ?? "").Trim();
            c.Description = (c.Description ?? "").Trim();
            string error = Validate(c);
            if (error != null) return error;

            if (c.ManagerId == null) return "A club must be created by a club manager.";
            if (Db.ScalarInt("SELECT COUNT(*) FROM dbo.Club WHERE Name = @n", Db.P("@n", c.Name)) > 0)
                return "A club with this name already exists.";

            Db.Exec("INSERT INTO dbo.Club(Name, Description, LogoPath, CategoryId, ManagerId, Status) VALUES(@n, @d, @l, @cat, @m, 'Pending')",
                Db.P("@n", c.Name), Db.P("@d", c.Description), Db.P("@l", c.LogoPath),
                Db.P("@cat", c.CategoryId), Db.P("@m", c.ManagerId));
            return null;
        }

        /// <summary>US6 - check ownership, validate, save. A rejected club that is edited is sent again to the administrator.</summary>
        public static string Update(Club c)
        {
            c.Name = (c.Name ?? "").Trim();
            c.Description = (c.Description ?? "").Trim();
            string error = Validate(c);
            if (error != null) return error;

            if (Db.ScalarInt("SELECT COUNT(*) FROM dbo.Club WHERE Name = @n AND ClubId <> @id",
                Db.P("@n", c.Name), Db.P("@id", c.ClubId)) > 0)
                return "A club with this name already exists.";

            int rows = Db.Exec(
                @"UPDATE dbo.Club SET Name = @n, Description = @d, LogoPath = @l, CategoryId = @cat,
                         Status = CASE WHEN Status = 'Rejected' THEN 'Pending' ELSE Status END,
                         ReviewComment = CASE WHEN Status = 'Rejected' THEN NULL ELSE ReviewComment END
                  WHERE ClubId = @id AND ManagerId = @m AND Status <> 'Suspended'",
                Db.P("@n", c.Name), Db.P("@d", c.Description), Db.P("@l", c.LogoPath),
                Db.P("@cat", c.CategoryId), Db.P("@id", c.ClubId), Db.P("@m", c.ManagerId));
            return rows == 0 ? "You can only edit your own clubs (a suspended club cannot be edited)." : null;
        }
    }
}
