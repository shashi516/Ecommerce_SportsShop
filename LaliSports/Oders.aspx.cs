using LaliSports.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports
{
    public partial class Oders : System.Web.UI.Page
    {
        DatabaseManager db = new DatabaseManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MaxReg"] == null)
            {
                Response.Redirect("home");
                return;
            }
            if (!IsPostBack)
            {
                BindOrder();
            }
        }

        protected void BindOrder()
        {
            string qry = "sp_getorder";
            SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@regNo", Session["MaxReg"])
                };
            DataTable dt = db.GetDataWithParam(qry, param);
            if (dt.Rows.Count> 0)
            {
                rptorder.DataSource = dt;
                rptorder.DataBind();
            }
        }

        protected void rptorder_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string orderNo = DataBinder.Eval(e.Item.DataItem, "OrderNo").ToString();

                Repeater rptItem = (Repeater)e.Item.FindControl("rptitem");

                string qry = $@"
                    SELECT 
                        p.productimg,
                        p.productId,
                        p.productName AS Name,
                        ot.*
                    FROM tblproduct p
                    INNER JOIN tbl_OrderItem ot 
                        ON ot.productId = p.productId
                    WHERE ot.OrderId = '{orderNo}'";

                DataTable dtItems = db.GetAllRecord(qry);

              
                rptItem.DataSource = dtItems;
                rptItem.DataBind();
            }
        }
        protected string GetFirstImage(object imagePaths)
        {
            if (imagePaths == null)
                return "default.jpg";

            string[] imgs = imagePaths.ToString().Split(',');
            return imgs.Length > 0 ? imgs[0] : "default.jpg";
        }

        protected void btnview_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            var item = (RepeaterItem)btn.NamingContainer;
            HiddenField hdnproductid = (HiddenField)item.FindControl("hdnproductid");
            HiddenField hdnorderid = (HiddenField)item.FindControl("hdnorderid");
            Response.Redirect("ViewOrderItemDetails?productid=" + hdnproductid.Value+ "&orderid=" + hdnorderid.Value);
        }
    }
}
