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
    public partial class Login : System.Web.UI.Page
    {
        DatabaseManager db = new DatabaseManager();
        string conStr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void check_login(string username, string password)
        {
            try
            {

                SqlConnection con = new SqlConnection(conStr);
                if (con.State != ConnectionState.Open)
                    con.Open();
                SqlCommand cmd = new SqlCommand("sp_userlogin", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@email", username);
                cmd.Parameters.AddWithValue("@password", password);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    Session["Pin"] = dt.Rows[0]["Password"].ToString();
                    Session["UserId"] = dt.Rows[0]["Email"].ToString();
                    Session["MaxReg"] = dt.Rows[0]["Regno"].ToString();
                    Response.Redirect("home");
                    //lbllogmsg.Text = "login successfully";
                }
                else
                {
                    lbllogmsg.Text = "Wrong UserID or Password";
                    lbllogmsg.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lbllogmsg.Text = "Database server has been expired,please renew as soon!" + ex;
                lbllogmsg.ForeColor = System.Drawing.Color.Red;
            }
        }
        protected void btnLogIn_Click(object sender, EventArgs e)
        {
            try
            {
                check_login(txtemaillog.Text.Trim(), txtpasslog.Text.Trim());
            }
            catch (Exception ex)
            {
                lbllogmsg.Text = "Error:- " + ex;
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("register");
        }
    }
}