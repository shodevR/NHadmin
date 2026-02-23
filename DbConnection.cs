using Microsoft.Data.SqlClient;
using System.Data;

namespace NHBackendMigration
{
    public class DbConnection
    {
        public string GetConnectionString()
        {
            var config = new ConfigurationBuilder()
                            .AddJsonFile("appsettings.json")
                            .Build();

            string connectionStr = config.GetConnectionString("ConnectionString");
            return connectionStr;
        }
        public Task<DataSet> GetDataSetAsync(String SPName, SqlParameter[] para, CancellationToken cts, int timeout)
        {
            return Task.Run(() =>
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    cts.ThrowIfCancellationRequested();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = SPName;
                    foreach (SqlParameter par in para)
                    {
                        cmd.Parameters.Add(par);
                    }
                    cmd.Connection = con;
                    cmd.CommandTimeout = timeout;
                    con.Open();
                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    con.Close();
                    con.Dispose();
                    return ds;
                }
            }, cts);

        }
        public async Task<string> GetJsonDataAsync(String SPName, SqlParameter[] para, CancellationToken cts)
        {
            string jsonOutputParam = "@jsonOutput";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(SPName, conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    foreach (SqlParameter par in para)
                    {
                        cmd.Parameters.Add(par);
                    }
                    // Create output parameter. "-1" is used for nvarchar(max)
                    cmd.Parameters.Add(jsonOutputParam, SqlDbType.NVarChar, -1).Direction = ParameterDirection.Output;

                    // Execute the command
                    await cmd.ExecuteNonQueryAsync();

                    // Get the values
                    string json = cmd.Parameters[jsonOutputParam].Value.ToString();
                    conn.Close();
                    return json;
                }
            }
        }
        public object GetExecuteScalarSP(String SPName, SqlParameter[] para)
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = SPName;
                foreach (SqlParameter par in para)
                {
                    cmd.Parameters.Add(par);
                }
                cmd.Connection = con;
                con.Open();
                return cmd.ExecuteScalar();
            }
        }
        public DataTable GetDataTable1(String SPName)
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = SPName;
                cmd.Connection = con;
                con.Open();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
        }
        public object GetExecuteScalarQry(String Qry, SqlParameter[] para)
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = Qry;
                foreach (SqlParameter par in para)
                {
                    cmd.Parameters.Add(par);
                }
                cmd.Connection = con;
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public DataTable GetDataTable(String SPName, SqlParameter[] para)
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = SPName;
                foreach (SqlParameter par in para)
                {
                    cmd.Parameters.Add(par);
                }
                cmd.Connection = con;
                con.Open();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
        }

        public DataSet GetDataSet(String SPName, SqlParameter[] para,string connectionstr)
        {
            using (SqlConnection con = new SqlConnection(connectionstr))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = SPName;
                foreach (SqlParameter par in para)
                {
                    cmd.Parameters.Add(par);
                }
                cmd.Connection = con;
                cmd.CommandTimeout = 1000;
                con.Open();
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);

                return ds;
            }
        }

        public int ExecuteNonQuerywithconnection(string spName, SqlParameter[] para, string connectionStr)
        {
            using (SqlConnection con = new SqlConnection(connectionStr))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = spName;
                foreach (SqlParameter par in para)
                {
                    cmd.Parameters.Add(par);
                }
                cmd.Connection = con;
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int ExecuteNonQuery(string spName, SqlParameter[] para)
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = spName;
                foreach (SqlParameter par in para)
                {
                    cmd.Parameters.Add(par);
                }
                cmd.Connection = con;
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
