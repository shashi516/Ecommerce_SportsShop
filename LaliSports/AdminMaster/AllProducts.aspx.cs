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
    public partial class AllProducts : System.Web.UI.Page
    {
        DatabaseManager db=new DatabaseManager();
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
                    binddata("0");
                    fillcollection();
                }
            }
            else
            {
                Response.Redirect("/admin/login");
            }
        }
        protected void binddata(string value)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@collectionid", value)
            };

            DataTable dt = db.GetDataWithParam("sp_getproduct", parameters);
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
        protected void fillcollection()
        {
            string qry = "select * from tbl_Collections";
            DataTable dt=db.GetAllRecord(qry);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ddlcollection.DataSource = dt;
                ddlcollection.DataTextField = "CollectionName";
                ddlcollection.DataValueField = "collectionId";
                ddlcollection.DataBind();
            }
            ddlcollection.Items.Insert(0, "ALL");
        }

        protected void ddlcollection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcollection.SelectedIndex > 0)
            {
                int id = Convert.ToInt32(ddlcollection.SelectedValue);
                binddata(id.ToString());
            }
            else
            {
                binddata("0");
            }
        }

        protected void lnkedit_Click(object sender, EventArgs e)
        {

            LinkButton lnk = (LinkButton)sender;
            RepeaterItem item = (RepeaterItem)lnk.NamingContainer;
            Label lblbind = (Label)item.FindControl("lblbind");
            string productId = lblbind.Text;

            Response.Redirect("/admin/editproduct?productId=" + productId);
        }

        protected void btndel_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();
                    LinkButton lkn = (LinkButton)sender;
                    RepeaterItem rpt = (RepeaterItem)lkn.NamingContainer;
                    Label lbind = (Label)rpt.FindControl("lblbind");
                    string qry = "delete from tblproduct where productId=" + lbind.Text + "";
                    SqlCommand cmd = new SqlCommand(qry, con);
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        Response.Write("<script>alert('Procduct Deleted')</script>");
                    }
                    else
                    {

                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}