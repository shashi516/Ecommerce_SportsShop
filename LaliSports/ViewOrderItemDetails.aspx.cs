using LaliSports.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports
{
    public partial class ViewOrderItemDetails : System.Web.UI.Page
    {
        DatabaseManager db=new DatabaseManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MaxReg"] == null)
            {
                Response.Redirect("login");
                return;
            }
            if(!IsPostBack)
            {
                int productId = Convert.ToInt32(Request.QueryString["productId"]);
                string orderNo = Request.QueryString["orderid"].ToString();
                bindorderDiscription(productId, orderNo);
            }
        }
        protected void bindorderDiscription(int productId, string orderNo)
        {
            string qry = $"select o.*,p.productimg as image,p.productid,ot.orderno,ot.regno FROM tbl_OrderItem o LEFT JOIN tblproduct p ON o.productid = p.productid LEFT JOIN [Orders] ot ON ot.orderno = o.orderid WHERE o.productid = {productId} AND o.orderid = '{orderNo}' and ot.regno=" + Session["MaxReg"].ToString();
            DataTable dt = db.GetAllRecord(qry);
            if(dt.Rows.Count > 0)
            {
                lblname.Text = dt.Rows[0]["productName"].ToString();
                lblorderno.Text= dt.Rows[0]["orderno"].ToString();
                lbldate.Text= dt.Rows[0]["createdate"].ToString();
                string imageUrl = "/UploadImage/"+GetFirstImage(dt.Rows[0]["image"].ToString());
                image.Attributes["src"] = imageUrl;
                lblprice.Text= string.Format("{0:f2}", Convert.ToDecimal(dt.Rows[0]["price"]));
                lblquantity.Text= dt.Rows[0]["Quantiy"].ToString();
                lbltotalprice.Text = string.Format("{0:f2}", Convert.ToDecimal(dt.Rows[0]["Totalprice"]));
            }
           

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