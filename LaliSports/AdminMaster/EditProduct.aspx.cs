using LaliSports.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports.AdminMaster
{
    public partial class EditProduct : System.Web.UI.Page
    {
        DatabaseManager db=new DatabaseManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MaxReg"] != null)
            {
                if (!IsPostBack)
                {
                    AdminMaster master = (AdminMaster)this.Master;
                    if (master != null)
                    {
                        master.PageTitle = "Edit Product";
                    }
                    int productid = Convert.ToInt32(Request.QueryString["productId"]);

                    ViewState["productid"] = productid;
                    fillEdit(productid);
                }
            }
            else
            {
                Response.Redirect("/admin/login");
            }
        }
        protected void fillEdit(int productid)
        {
            string qry = "select * from tblproduct where productId="+productid;
            DataTable dt = db.GetAllRecord(qry);
            if(dt.Rows.Count > 0)
            {
                txtname.Text = dt.Rows[0]["ProductName"].ToString();
                txtprice.Text = dt.Rows[0]["price"].ToString();
                txtquantity.Text = dt.Rows[0]["Quantity"].ToString();
                txtsellprice.Text = dt.Rows[0]["discountedPrice"].ToString();
                txtpercentage.Text = dt.Rows[0]["discountPercentage"].ToString();
            }
        }

        protected void btnaddproduct_Click(object sender, EventArgs e)
        {
            string qry = "sp_updateproduct";

            SqlParameter[] prodUpdate = new SqlParameter[7];

            prodUpdate[0] = new SqlParameter("@productname", SqlDbType.VarChar, 100);
            prodUpdate[0].Value=txtname.Text.Trim();
            prodUpdate[1] = new SqlParameter("@price", SqlDbType.Money);
            prodUpdate[1].Value = txtprice.Text.Trim();
            prodUpdate[2] = new SqlParameter("@percentage", SqlDbType.Int,4);
            prodUpdate[2].Value = txtpercentage.Text.Trim();
            prodUpdate[3] = new SqlParameter("@discountedprice", SqlDbType.Money);
            prodUpdate[3].Value = txtsellprice.Text.Trim();
            prodUpdate[4] = new SqlParameter("@quantity", SqlDbType.VarChar, 100);
            prodUpdate[4].Value = txtquantity.Text.Trim();
            prodUpdate[5] = new SqlParameter("@productid", SqlDbType.Int, 4);
            prodUpdate[5].Value = ViewState["productid"];
            prodUpdate[6] = new SqlParameter("@intRes", SqlDbType.Int, 4);
            prodUpdate[6].Direction = ParameterDirection.Output;

            int Res = db.InsertUpdateAndDelete(prodUpdate, qry);

            if(Res>0)
            {
                Response.Redirect("/admin/allproduct");
            }
            else
            {
                lblMsg.Text = "unable to update due to some internal error !";
            }
        }
    }
}