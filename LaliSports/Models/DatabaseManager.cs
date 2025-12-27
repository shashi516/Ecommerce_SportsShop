using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LaliSports.Models
{
    public class DatabaseManager
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["mycon"].ConnectionString);
        SqlCommand cmd = null;
        public int InsertUpdateAndDelete(SqlParameter[] parameters, string procedureName)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["mycon"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(procedureName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();

                  
                    foreach (SqlParameter param in parameters)
                    {
                        if (param.Direction == ParameterDirection.Output)
                        {
                            result = Convert.ToInt32(param.Value);
                            break;
                        }
                    }
                }
            }

            return result;
        }

        public DataTable GetAllRecord(string command)
        {
            cmd = new SqlCommand(command, con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter sa = new SqlDataAdapter(command, con);
            DataTable dt = new DataTable();
            sa.Fill(dt);
            return dt;
        }
        public DataSet GetAllListWiseData(string command)
        {
            cmd = new SqlCommand(command, con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter sa = new SqlDataAdapter(command, con);
            DataSet ds = new DataSet();
            sa.Fill(ds);
            return ds;
        }

        public DataTable GetDataWithParam(string procedureName, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            string connectionString = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddRange(parameters);

                        con.Open();

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
            return dt;
        }
    }
}