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

namespace LaliSports.AdminMaster
{
    public partial class OrderList : System.Web.UI.Page
    {
        DatabaseManager db = new DatabaseManager();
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
                        master.PageTitle = "All Products";
                    }
                    binddata();
                }
            }
            else
            {
                Response.Redirect("/admin/login");
            }
        }
        protected void binddata()
        {
            string qry = "sp_getorderadmin";
            DataTable dt=db.GetAllRecord(qry);
            if(dt.Rows.Count > 0)
            {
                repeater.DataSource=dt;
                repeater.DataBind();
            }
            else
            {
                repeater.DataSource = null;
                repeater.DataBind();
            }
        }

        protected void lnkedit_Click(object sender, EventArgs e)
        {
            LinkButton lnk=(LinkButton)sender;
            RepeaterItem rpt = (RepeaterItem)lnk.NamingContainer;
            Label lblbind = (Label)rpt.FindControl("lblbind");
            Response.Redirect("/admin/OrderDiscription?orderNo=" + lblbind.Text);
        }
    }
}