using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ThiTracNghiemSimple
{
    public static class Db
    {
        private static string GetConnectionString(string campus)
        {
            // campus: "CS1" hoặc "CS2"
            string name = campus == "CS2" ? "Conn_CS2" : "Conn_CS1";
            var cs = ConfigurationManager.ConnectionStrings[name];
            if (cs == null)
            {
                throw new Exception("Không tìm thấy connection string: " + name);
            }
            return cs.ConnectionString;
        }

        public static SqlConnection GetConnection(string campus)
        {
            return new SqlConnection(GetConnectionString(campus));
        }

        public static DataTable Query(string sql, string campus, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection(campus))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
        }

        public static int ExecStored(string spName, string campus, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection(campus))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
