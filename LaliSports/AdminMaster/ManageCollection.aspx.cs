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
using System.Xml.Linq;

namespace LaliSports.AdminMaster
{
    public partial class ManageCollection : System.Web.UI.Page
    {
        DatabaseManager db = new DatabaseManager();
        string constr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                AdminMaster master = (AdminMaster)this.Master;
                if (master != null)
                {
                    master.PageTitle = "Manage Collection";
                }
                fillCollection();

            }
        }
        protected void fillCollection()
        {
            string qry = "select * from tbl_Collections";
            DataTable dt = db.GetAllRecord(qry);
            if (dt.Rows.Count > 0)
            {
                repeater.DataSource = dt;
                repeater.DataBind();
            }
            else
            {
                repeater.DataSource = null;
                repeater.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string qry = "insert into tbl_Collections (CollectionName,TotalProduct,Active) values (@collectionname,0,1)";

            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.Parameters.AddWithValue("@collectionname", txtcollection.Text.Trim());
                cmd.ExecuteNonQuery();
            }
            fillCollection();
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
                    string qry = "delete from tbl_Collections where collectionId=" + lbind.Text + "";
                    SqlCommand cmd = new SqlCommand(qry, con);
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        Response.Write("<script>alert('Collection Deleted')</script>");
                        fillCollection();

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