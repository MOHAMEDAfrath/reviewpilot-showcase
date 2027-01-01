using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using SchoolWebFormsVS;

namespace SchoolWebFormsVS
{
    public static class DBHelper
    {
        private static string GetConnString()
        {
            return ConfigurationManager.ConnectionStrings["SchoolDB"].ConnectionString;
        }

        public static DataTable ExecuteSelect(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (var da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}