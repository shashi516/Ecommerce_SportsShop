using LaliSports.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports
{
    public partial class userProfile : System.Web.UI.Page
    {
        DatabaseManager db = new DatabaseManager();
        string conStr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            fillrecord();
        }
        protected void fillrecord()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                string qry = "select * from user_master where regno=" + Session["MaxReg"];
                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.Parameters.AddWithValue("@regno", Session["MaxReg"]);
                SqlDataAdapter sdt = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sdt.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    txtname.Text = dt.Rows[0]["userName"].ToString();
                    txtemail.Text = dt.Rows[0]["Email"].ToString();
                    txtadd.Text = dt.Rows[0]["Address"].ToString();
                    txtpass.Text = dt.Rows[0]["Password"].ToString();
                    txtgender.Text = dt.Rows[0]["gender"].ToString();
                    txtphone.Text = dt.Rows[0]["Phone"].ToString();
                }
            }
        }
    }
}