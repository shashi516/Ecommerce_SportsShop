using LaliSports.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports
{
    public partial class allProducts : System.Web.UI.Page
    {
        DatabaseManager db=new DatabaseManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                int lblcollectionId = Convert.ToInt32(Request.QueryString["collectionId"]);
                getproduct(lblcollectionId);
            }
        }
        protected void getproduct(int lblcollectionId)
        {
            string qry = "SELECT p.productId as productId, p.ProductName,p.productimg, p.price, p.discountedPrice, p.discountPercentage,c.CollectionName as CollName FROM tblproduct p inner join tbl_Collections c on p.collectionName=c.collectionId WHERE p.collectionName =" + lblcollectionId;
            DataTable dt = db.GetAllRecord(qry);

            if (dt.Rows.Count > 0)
            {
                StringBuilder str = new StringBuilder();

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string productId= dt.Rows[i]["productId"].ToString();
                    string productName = dt.Rows[i]["ProductName"].ToString();
                    string actualPrice = string.Format("{0:F1}", Convert.ToDecimal(dt.Rows[i]["price"]));
                    string discountPrice = string.Format("{0:F1}", Convert.ToDecimal(dt.Rows[i]["discountedPrice"]));
                    string discountPercentage = dt.Rows[i]["discountPercentage"].ToString();
                    string imagePaths = dt.Rows[i]["productimg"].ToString();
                    string[] imageArray = imagePaths.Split(',');
                    lbltitle.Text= dt.Rows[i]["CollName"].ToString();

                    str.Append("<div class='col-sm-6 col-lg-3 col-md-4 p-3'>");
                    str.Append("<div class='productbox rounded'>");
                    str.Append("<div class='prodimg'>");
                    str.Append("<img src='/UploadImage/" + imageArray[0] + "' class='imgproduct' />");
                    str.Append("</div>");
                    str.Append("<a href='aboutProduct?productId=" + productId + "' class='btnname'>");
                    str.Append("<div class='prodis'>");
                    str.Append("<p>" + productName + "</p>");
                    str.Append("<p>Price: <span class='actualprice'>" + actualPrice + " Rs.</span>");
                    str.Append("&nbsp;<span class='discountprice'>" + discountPrice + " Rs.</span></p>");
                    str.Append("<p style='margin-top: -17px'>Discount: <span style='color: red'>" + discountPercentage + "%</span></p>");
                    str.Append("</div>");
                    str.Append("</div>");
                    str.Append("</a>");
                    str.Append("</div>");
                }
                colrow.InnerHtml = str.ToString();
            }
        }

        protected void ddlsortby_SelectedIndexChanged(object sender, EventArgs e)
        {
            int lblcollectionId = Convert.ToInt32(Request.QueryString["collectionId"]);
            if (ddlsortby.SelectedValue == "0")
            {
                getproduct(lblcollectionId);
            }
            if (ddlsortby.SelectedValue == "1")
            {
                string qry = "SELECT p.productId as productId, p.ProductName,p.productimg, p.price, p.discountedPrice, p.discountPercentage,c.CollectionName as CollName FROM tblproduct p inner join tbl_Collections c on p.collectionName=c.collectionId WHERE p.collectionName ='" + lblcollectionId + "' " + "order by p.discountedPrice asc";
                DataTable dt = db.GetAllRecord(qry);

                if (dt.Rows.Count > 0)
                {
                    StringBuilder str = new StringBuilder();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string productId = dt.Rows[i]["productId"].ToString();
                        string productName = dt.Rows[i]["ProductName"].ToString();
                        string actualPrice = string.Format("{0:F1}", Convert.ToDecimal(dt.Rows[i]["price"]));
                        string discountPrice = string.Format("{0:F1}", Convert.ToDecimal(dt.Rows[i]["discountedPrice"]));
                        string discountPercentage = dt.Rows[i]["discountPercentage"].ToString();
                        string imagePaths = dt.Rows[i]["productimg"].ToString();
                        string[] imageArray = imagePaths.Split(',');
                        lbltitle.Text = dt.Rows[i]["CollName"].ToString();

                        str.Append("<div class='col-sm-6 col-lg-3 col-md-4 p-3'>");
                        str.Append("<div class='productbox rounded'>");
                        str.Append("<div class='prodimg'>");
                        str.Append("<img src='/UploadImage/" + imageArray[0] + "' class='imgproduct' />");
                        str.Append("</div>");
                        str.Append("<a href='aboutProduct?productId=" + productId + "' class='btnname'>");
                        str.Append("<div class='prodis'>");
                        str.Append("<p>" + productName + "</p>");
                        str.Append("<p>Price: <span class='actualprice'>" + actualPrice + " Rs.</span>");
                        str.Append("&nbsp;<span class='discountprice'>" + discountPrice + " Rs.</span></p>");
                        str.Append("<p style='margin-top: -17px'>Discount: <span style='color: red'>" + discountPercentage + "%</span></p>");
                        str.Append("</div>");
                        str.Append("</div>");
                        str.Append("</a>");
                        str.Append("</div>");
                    }
                    colrow.InnerHtml = str.ToString();
                }
            }
            if (ddlsortby.SelectedValue == "2")
            {
                string qry = "SELECT p.productId as productId, p.ProductName,p.productimg, p.price, p.discountedPrice, p.discountPercentage,c.CollectionName as CollName FROM tblproduct p inner join tbl_Collections c on p.collectionName=c.collectionId WHERE p.collectionName ='" + lblcollectionId + "' " + "order by p.discountedPrice desc";
                DataTable dt = db.GetAllRecord(qry);

                if (dt.Rows.Count > 0)
                {
                    StringBuilder str = new StringBuilder();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string productId = dt.Rows[i]["productId"].ToString();
                        string productName = dt.Rows[i]["ProductName"].ToString();
                        string actualPrice = string.Format("{0:F1}", Convert.ToDecimal(dt.Rows[i]["price"]));
                        string discountPrice = string.Format("{0:F1}", Convert.ToDecimal(dt.Rows[i]["discountedPrice"]));
                        string discountPercentage = dt.Rows[i]["discountPercentage"].ToString();
                        string imagePaths = dt.Rows[i]["productimg"].ToString();
                        string[] imageArray = imagePaths.Split(',');
                        lbltitle.Text = dt.Rows[i]["CollName"].ToString();

                        str.Append("<div class='col-sm-6 col-lg-3 col-md-4 p-3'>");
                        str.Append("<div class='productbox rounded'>");
                        str.Append("<div class='prodimg'>");
                        str.Append("<img src='/UploadImage/" + imageArray[0] + "' class='imgproduct' />");
                        str.Append("</div>");
                        str.Append("<a href='aboutProduct?productId=" + productId + "' class='btnname'>");
                        str.Append("<div class='prodis'>");
                        str.Append("<p>" + productName + "</p>");
                        str.Append("<p>Price: <span class='actualprice'>" + actualPrice + " Rs.</span>");
                        str.Append("&nbsp;<span class='discountprice'>" + discountPrice + " Rs.</span></p>");
                        str.Append("<p style='margin-top: -17px'>Discount: <span style='color: red'>" + discountPercentage + "%</span></p>");
                        str.Append("</div>");
                        str.Append("</div>");
                        str.Append("</a>");
                        str.Append("</div>");
                    }
                    colrow.InnerHtml = str.ToString();
                }
            }
        }
    }
}