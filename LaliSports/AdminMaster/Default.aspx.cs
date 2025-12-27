using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports.AdminMaster
{
    public partial class Default : System.Web.UI.Page
    {
        string constr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MaxReg"] != null)
            {
                if (!IsPostBack)
                {
                    AdminMaster master = (AdminMaster)this.Master;
                    if (master != null)
                    {
                        master.PageTitle = "Dashboard";
                    }
                    count();
                }
            }
            else
            {
                Response.Redirect("/admin/login");
            }
        }
        protected void count()
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                string qry = "select count (*) from User_master";
                string qry1 = "select count (*) from Orders";
                string qry2 = "select count(*) from tblproduct";
                string qry3 = "select count(*) from tbl_Message";
                SqlCommand cmd = new SqlCommand(qry, con);
                SqlCommand cmd1 = new SqlCommand(qry1, con);
                SqlCommand cmd2 = new SqlCommand(qry2, con);
                SqlCommand cmd3 = new SqlCommand(qry3, con);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                int countattempt = Convert.ToInt32(cmd1.ExecuteScalar());
                int countexam = Convert.ToInt32(cmd2.ExecuteScalar());
                int countmsg = Convert.ToInt32(cmd3.ExecuteScalar());
                lblexam.Text = countexam.ToString();
                lblattempt.Text = countattempt.ToString();
                lblusercount.Text = count.ToString();
                lblss.Text=countmsg.ToString();

            }
        }
    }
}