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
    public partial class OrderDiscription : System.Web.UI.Page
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
                    string orderno = Request.QueryString["orderNo"].ToString();
                    binddata(orderno);
                }
            }
            else
            {
                Response.Redirect("/admin/login");
            }
        }
        protected void binddata(string value)
        {
            SqlParameter[] parameters = new SqlParameter[1]
            {
                new SqlParameter("@orderId", value)
            };

            DataTable dt = db.GetDataWithParam("sp_getorderItem", parameters);
            repeater.DataSource = dt;
            repeater.DataBind();
        }
        protected string GetFirstImage(object imagePaths)
        {
            if (imagePaths == null)
                return "default.jpg";

            string[] imgs = imagePaths.ToString().Split(',');
            return imgs.Length > 0 ? imgs[0] : "default.jpg";
        }
    }
}