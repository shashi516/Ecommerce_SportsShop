using LaliSports.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace LaliSports
{
    public partial class generalMaster : System.Web.UI.MasterPage
    {
        DatabaseManager db = new DatabaseManager();
        string constr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MaxReg"] == null)
            {
                userprofile.Visible = false;
                btnsignin.Visible = true;
                btnsignup.Visible = true;
                lblcountcartitem.Visible = false;
                carticons.Visible = false;
            }
            else
            {
                if (!IsPostBack)
                {
                    userprofile.Visible = true;
                    btnsignin.Visible = false;
                    btnsignup.Visible = false;
                    count();
                    lblcountcartitem.Visible=true;
                    carticons.Visible = true;
                }
            }
        }

        protected void btnMsg_Click(object sender, EventArgs e)
        {
            if (txtfirst.Text == "")
            {
                lblmsg.Text = "Enter first name";
                txtfirst.Focus();
                return;
            }
            if(txtlast.Text == "")
            {
                lblmsg.Text = "Enter last name";
                txtlast.Focus();
                return;
            }
            if (txtphone.Text == "")
            {
                lblmsg.Text = "Enter Mobile Number";
                txtphone.Focus();
                return;
            }
            if (txtmsg.Text == "")
            {
                lblmsg.Text = "Enter Mobile Number";
                txtmsg.Focus();
                return;
            }

            string spstr = "sp_msg";

            SqlParameter[] objIns = new SqlParameter[5];

            objIns[0] = new SqlParameter("@first", SqlDbType.VarChar, 50);
            objIns[0].Value = txtfirst.Text.Trim();
            objIns[1] = new SqlParameter("@last", SqlDbType.VarChar, 50);
            objIns[1].Value = txtlast.Text.Trim();
            objIns[2] = new SqlParameter("@phone", SqlDbType.BigInt, 8);
            objIns[2].Value = txtphone.Text.Trim();
            objIns[3] = new SqlParameter("@msg", SqlDbType.VarChar, 2000);
            objIns[3].Value = txtmsg.Text.Trim();
            objIns[4] = new SqlParameter("@intRes", SqlDbType.Int, 4);
            objIns[4].Direction = ParameterDirection.Output;

            int Res = db.InsertUpdateAndDelete(objIns, spstr);
            if (Res > 0)
            {
                string script = @"
                <script>
                    Swal.fire({
                    title: 'Sent',
                    text: 'Message sent successfully!',
                    icon: 'success', 
                    });
                </script>";

                ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert", script, false);
                clear();
            }

        }
        protected void clear()
        {
            txtfirst.Text = "";
            txtmsg.Text = "";
            txtlast.Text = "";
            txtphone.Text = "";
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {           
                Response.Redirect("Search?query=" + Server.UrlEncode(searchTerm));
            }
        }
        protected void count()
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                string qry = "select count (*) from Cart";
                
               
                SqlCommand cmd = new SqlCommand(qry, con);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count > 0)
                {
                    lblcountcartitem.Text = count.ToString();
                    lblcountcartitem.Visible = true;

                }
                else
                {
                    lblcountcartitem.Visible=false;
                }
            }
        }
    }
}