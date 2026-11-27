using System;
using System.Data;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Controllers
{
    /// <summary>US1 - Login and role-based access (verify credentials, identify the role).</summary>
    public static class AuthController
    {
        public static User Login(string email, string password, out string error)
        {
            error = null;
            email = (email ?? "").Trim();
            if (email.Length == 0 || string.IsNullOrEmpty(password))
            {
                error = "Please enter your email and your password.";
                return null;
            }

            DataTable dt = Db.Query(
                "SELECT StudentId, FullName, Email, [Role], IsActive, PasswordHash FROM dbo.Student WHERE Email = @e",
                Db.P("@e", email));

            if (dt.Rows.Count == 0 || (string)dt.Rows[0]["PasswordHash"] != PasswordHasher.Hash(password))
            {
                error = "Incorrect email or password.";
                return null;
            }

            DataRow r = dt.Rows[0];
            if (!(bool)r["IsActive"])
            {
                error = "This account has been disabled.";
                return null;
            }

            return new User
            {
                StudentId = (int)r["StudentId"],
                FullName = (string)r["FullName"],
                Email = (string)r["Email"],
                Role = (string)r["Role"],
                IsActive = true
            };
        }
    }
}
