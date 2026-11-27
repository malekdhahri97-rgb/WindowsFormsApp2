using System;
using System.Collections.Generic;
using System.Data;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Controllers
{
    /// <summary>
    /// Sprint 1 - administrator: US7 validate club requests, US8 manage clubs (edit, suspend, delete),
    /// US9 manage club managers (assign, remove). Every method first verifies the administrator's permissions.
    /// </summary>
    public static class AdminController
    {
        static string CheckAdmin()
        {
            return Session.IsAdmin ? null : "Only an administrator can do this.";
        }

        // =============== US7 - validate club requests ===============
        public static DataTable GetPending()
        {
            return Db.Query(
                @"SELECT c.ClubId AS Id, c.Name AS Club, cat.Name AS Category, ISNULL(m.FullName, '-') AS Manager,
                         CONVERT(VARCHAR(16), c.CreatedAt, 120) AS Submitted, c.Description
                  FROM dbo.Club c
                  JOIN dbo.Category cat ON cat.CategoryId = c.CategoryId
                  LEFT JOIN dbo.Student m ON m.StudentId = c.ManagerId
                  WHERE c.Status = 'Pending' ORDER BY c.CreatedAt");
        }

        /// <summary>Approve (Pending -> Approved) or reject (Pending -> Rejected, comment required) a club request.</summary>
        public static string Decide(int clubId, bool approve, string comment)
        {
            string denied = CheckAdmin();
            if (denied != null) return denied;

            comment = (comment ?? "").Trim();
            if (!approve && comment.Length == 0) return "Please write a comment explaining why the club is rejected.";
            if (comment.Length > 500) return "The comment is too long (500 characters maximum).";

            Club club = ClubController.GetById(clubId);
            if (club == null) return "Club not found.";
            if (club.Status != "Pending") return "This club is not waiting for validation.";

            Db.Exec("UPDATE dbo.Club SET Status = @s, ReviewComment = @c WHERE ClubId = @id",
                Db.P("@s", approve ? "Approved" : "Rejected"),
                Db.P("@c", comment.Length == 0 ? null : comment),
                Db.P("@id", clubId));
            return null;
        }

        // =============== US8 - manage clubs ===============
        public static DataTable GetAllClubs()
        {
            return Db.Query(
                @"SELECT c.ClubId AS Id, c.Name AS Club, cat.Name AS Category, ISNULL(m.FullName, '-') AS Manager, c.Status
                  FROM dbo.Club c
                  JOIN dbo.Category cat ON cat.CategoryId = c.CategoryId
                  LEFT JOIN dbo.Student m ON m.StudentId = c.ManagerId
                  ORDER BY c.Name");
        }

        /// <summary>Edit any club (name, description, category, logo). Status and manager are not changed here.</summary>
        public static string UpdateClub(Club c)
        {
            string denied = CheckAdmin();
            if (denied != null) return denied;

            c.Name = (c.Name ?? "").Trim();
            c.Description = (c.Description ?? "").Trim();
            string error = ClubController.Validate(c);
            if (error != null) return error;

            if (Db.ScalarInt("SELECT COUNT(*) FROM dbo.Club WHERE Name = @n AND ClubId <> @id",
                Db.P("@n", c.Name), Db.P("@id", c.ClubId)) > 0)
                return "A club with this name already exists.";

            int rows = Db.Exec(
                "UPDATE dbo.Club SET Name = @n, Description = @d, LogoPath = @l, CategoryId = @cat WHERE ClubId = @id",
                Db.P("@n", c.Name), Db.P("@d", c.Description), Db.P("@l", c.LogoPath),
                Db.P("@cat", c.CategoryId), Db.P("@id", c.ClubId));
            return rows == 0 ? "Club not found." : null;
        }

        /// <summary>Suspend an approved club (hidden from students) or reactivate a suspended one.</summary>
        public static string SetSuspended(int clubId, bool suspend)
        {
            string denied = CheckAdmin();
            if (denied != null) return denied;

            Club club = ClubController.GetById(clubId);
            if (club == null) return "Club not found.";
            if (suspend && club.Status != "Approved") return "Only an approved club can be suspended.";
            if (!suspend && club.Status != "Suspended") return "This club is not suspended.";

            Db.Exec("UPDATE dbo.Club SET Status = @s WHERE ClubId = @id",
                Db.P("@s", suspend ? "Suspended" : "Approved"), Db.P("@id", clubId));
            return null;
        }

        public static string DeleteClub(int clubId)
        {
            string denied = CheckAdmin();
            if (denied != null) return denied;

            Club club = ClubController.GetById(clubId);
            if (club == null) return "Club not found.";

            Db.Exec("DELETE FROM dbo.Club WHERE ClubId = @id", Db.P("@id", clubId));
            Files.Delete(club.LogoPath);
            return null;
        }

        // =============== US9 - manage club managers ===============
        /// <summary>The active accounts that have the role Manager.</summary>
        public static List<User> GetManagers()
        {
            var list = new List<User>();
            foreach (DataRow r in Db.Query(
                "SELECT StudentId, FullName, Email FROM dbo.Student WHERE [Role] = 'Manager' AND IsActive = 1 ORDER BY FullName").Rows)
                list.Add(new User { StudentId = (int)r["StudentId"], FullName = (string)r["FullName"], Email = (string)r["Email"], Role = "Manager", IsActive = true });
            return list;
        }

        public static string AssignManager(int clubId, int managerId)
        {
            string denied = CheckAdmin();
            if (denied != null) return denied;

            Club club = ClubController.GetById(clubId);
            if (club == null) return "Club not found.";
            if (Db.ScalarInt("SELECT COUNT(*) FROM dbo.Student WHERE StudentId = @m AND [Role] = 'Manager' AND IsActive = 1", Db.P("@m", managerId)) == 0)
                return "The selected account is not an active club manager.";
            if (club.ManagerId == managerId) return "This manager is already assigned to this club.";

            Db.Exec("UPDATE dbo.Club SET ManagerId = @m WHERE ClubId = @id", Db.P("@m", managerId), Db.P("@id", clubId));
            return null;
        }

        public static string RemoveManager(int clubId)
        {
            string denied = CheckAdmin();
            if (denied != null) return denied;

            Club club = ClubController.GetById(clubId);
            if (club == null) return "Club not found.";
            if (club.ManagerId == null) return "This club has no manager.";

            Db.Exec("UPDATE dbo.Club SET ManagerId = NULL WHERE ClubId = @id", Db.P("@id", clubId));
            return null;
        }
    }
}
