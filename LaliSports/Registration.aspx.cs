using LaliSports.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;


namespace LaliSports
{
    public partial class Registration : System.Web.UI.Page
    {
        DatabaseManager db=new DatabaseManager();
        string conStr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {

            }
        }

        protected void btnEmpRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (validation())
                {
                    string qry = "sp_userReg";

                    SqlParameter[] objIns = new SqlParameter[6];

                    objIns[0] = new SqlParameter("@userName", SqlDbType.VarChar, 50);
                    objIns[0].Value = txtname.Text.Trim();

                    objIns[1] = new SqlParameter("@Email", SqlDbType.VarChar, 50);
                    objIns[1].Value = txtemail.Text.Trim();

                    objIns[2] = new SqlParameter("@Phone", SqlDbType.BigInt, 8);
                    objIns[2].Value = txtphone.Text.Trim();

                    objIns[3] = new SqlParameter("@Password", SqlDbType.VarChar, 50);
                    objIns[3].Value = txtPassword.Text.Trim();

                    objIns[4] = new SqlParameter("@gender", SqlDbType.VarChar, 20);
                    objIns[4].Value = rblEmpGender.SelectedValue;

                    objIns[5] = new SqlParameter("@intRes", SqlDbType.Int, 4);
                    objIns[5].Direction = ParameterDirection.Output;

                    int Res = db.InsertUpdateAndDelete(objIns, qry);
                    if (Res > 0)
                    {
                        string script = @"
                <script>
                    Swal.fire({
                    title: 'Sent',
                    text: 'Registration successfully!',
                    icon: 'success', 
                    });
                </script>";

                        ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert", script, false);

                    }
                }
                else
                {
                    Response.Write("<script>alert('All fields are required')</script>");
                }
            }
            catch(Exception ex)
            {

            }
        }
        protected bool validation()
        {
            if (txtname.Text == "")
            {
                lblMsg.Text = "Enter Name..!";
                txtname.Focus();
                return false;
            }
            if (txtemail.Text == "")
            {
                lblMsg.Text = "Enter Email..!";
                txtemail.Focus();
                return false;
            }
            if (txtphone.Text == "")
            {
                lblMsg.Text = "Enter Phone Number..!";
                txtphone.Focus();
                return false;
            }
            if (rblEmpGender.SelectedValue == "0")
            {
                lblMsg.Text = "Select Gender..!";
                rblEmpGender.Focus();
                return false;
            }
            if (txtPassword.Text == "")
            {
                lblMsg.Text = "Enter Password..!";
                txtPassword.Focus();
                return false;
            }
            if (txtConfirmPassword.Text == "")
            {
                lblMsg.Text = "Enter Password..!";
                txtPassword.Focus();
                return false;
            }
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                lblMsg.Text = "Password and confirm password must be same..!";
                txtConfirmPassword.Focus();
                return false;
            }
            lblMsg.Text = "";
            return true;

        }

        protected void btnLogin1_Click(object sender, EventArgs e)
        {
            Response.Redirect("login");
        }
        
    }
}