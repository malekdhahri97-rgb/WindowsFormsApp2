using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace WindowsFormsApp2.Helpers
{
    /// <summary>Small ADO.NET helper used by all controllers.</summary>
    public static class Db
    {
        public const string DatabaseName = "UniversityClubs";

        // Default: SQL Server LocalDB (installed with Visual Studio).
        // To use another server, create a file named dbserver.txt next to the .exe
        // containing e.g.  .\SQLEXPRESS
        public static string Server = @"(localdb)\MSSQLLocalDB";

        static Db()
        {
            try
            {
                string f = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dbserver.txt");
                if (File.Exists(f))
                {
                    string line = File.ReadAllText(f).Trim();
                    if (line.Length > 0) Server = line;
                }
            }
            catch { }
        }

        public static string MasterConnectionString
        {
            get { return "Server=" + Server + ";Database=master;Integrated Security=True;Connect Timeout=15"; }
        }

        public static string ConnectionString
        {
            get { return "Server=" + Server + ";Database=" + DatabaseName + ";Integrated Security=True;Connect Timeout=15"; }
        }

        /// <summary>Creates a parameter; null becomes DBNull.</summary>
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static DataTable Query(string sql, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) { da.Fill(dt); }
                return dt;
            }
        }

        public static int Exec(string sql, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                cn.Open();
                object o = cmd.ExecuteScalar();
                return o == DBNull.Value ? null : o;
            }
        }

        public static int ScalarInt(string sql, params SqlParameter[] ps)
        {
            object o = Scalar(sql, ps);
            return o == null ? 0 : Convert.ToInt32(o);
        }
    }
}
