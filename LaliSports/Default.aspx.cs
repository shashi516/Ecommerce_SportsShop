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
    public partial class Default : System.Web.UI.Page
    {
        DatabaseManager db=new DatabaseManager();
        
       

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                getproduct();
                getTeamSports();
                getclothesports();
                getshoesports();
                
            }
        }
        protected void getproduct()
        {
            try
            {
                string qry = "SELECT top 4 productId,ProductName,productimg, price, discountedPrice, discountPercentage FROM tblproduct WHERE collectionName = 1 order by productId desc";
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
                      


                        str.Append("<div class='col-lg-3 col-md-4 col-sm-6 p-3'>");
                        str.Append("<div class='productbox rounded'>");
                        str.Append("<div class='prodimg'>");
                        str.Append("<img src='/UploadImage/" + imageArray[0]+"' class='imgproduct' />");
                        str.Append("</div>");
                        str.Append("<a href='productDiscription.aspx?productId=" + productId + "' class='btnname'>");
                        str.Append("<div class='prodis'>");
                        str.Append("<p>" + productName + "</p>");
                        str.Append("<p>Price: <span class='actualprice'>" + actualPrice + " Rs.</span>");
                        str.Append("&nbsp;<span class='discountprice'>" + discountPrice + " Rs.</span></p>");
                        str.Append("<p style='margin-top: -17px'>Discount: <span style='color: red'>" + discountPercentage + "%</span></p>");
                        str.Append("</div>");
                        str.Append("<div class='mb-0' style='text-align:center'>");
                        str.Append("</div>");
                        str.Append("</div>");
                        str.Append("</a>");
                        str.Append("</div>");
                    }
                    colrow.InnerHtml = str.ToString();
                }
            }catch(Exception ex)
            {
                lblmsg.Text= ex.Message;
            }
        }
        protected void getTeamSports()
        {
            string qry = "SELECT top 4 productId,ProductName,productimg, price, discountedPrice, discountPercentage FROM tblproduct WHERE collectionName = 2 order by productId desc";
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

                    str.Append("<div class='col-lg-3 col-md-4 col-sm-6 p-3'>");
                    str.Append("<div class='productbox rounded'>");
                    str.Append("<div class='prodimg'>");
                    str.Append("<img  src='/UploadImage/" + imageArray[0] + "' class='imgproduct' />");
                    str.Append("</div>");
                    str.Append("<a href='productDiscription.aspx?productId=" + productId + "' class='btnname'>");
                    str.Append("<div class='prodis'>");
                    str.Append("<p>" + productName + "</p>");
                    str.Append("<p>Price: <span class='actualprice'>" + actualPrice + " Rs.</span>");
                    str.Append("&nbsp;<span class='discountprice'>" + discountPrice + " Rs.</span></p>");
                    str.Append("<p style='margin-top: -17px'>Discount: <span style='color: red'>" + discountPercentage + "%</span></p>");
                    str.Append("</div>");
                    str.Append("<div class='mb-0' style='text-align:center'>");
                    str.Append("</div>");
                    str.Append("</div>");
                    str.Append("</a>");

                    str.Append("</div>");
                }
                teamsports.InnerHtml = str.ToString();
            }
        }

        protected void getclothesports()
        {
            string qry = "SELECT top 4 productId,ProductName,productimg, price, discountedPrice, discountPercentage FROM tblproduct WHERE collectionName = 3 order by productId desc";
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

                    str.Append("<div class='col-lg-3 col-md-4 col-sm-6 p-3'>");
                    str.Append("<div class='productbox rounded'>");
                    str.Append("<div class='prodimg'>");
                    str.Append("<img  src='/UploadImage/" + imageArray[0] + "' class='imgproduct' />");
                    str.Append("</div>");
                    str.Append("<a href='productDiscription.aspx?productId=" + productId + "' class='btnname'>");
                    str.Append("<div class='prodis'>");
                    str.Append("<p>" + productName + "</p>");
                    str.Append("<p>Price: <span class='actualprice'>" + actualPrice + " Rs.</span>");
                    str.Append("&nbsp;<span class='discountprice'>" + discountPrice + " Rs.</span></p>");
                    str.Append("<p style='margin-top: -17px'>Discount: <span style='color: red'>" + discountPercentage + "%</span></p>");
                    str.Append("</div>");
                    str.Append("<div class='mb-0' style='text-align:center'>");
                    str.Append("</div>");
                    str.Append("</div>");
                    str.Append("</a>");
                    str.Append("</div>");
                }
                clothesports.InnerHtml = str.ToString();
            }
        }
        protected void getshoesports()
        {
            string qry = "SELECT top 4 productId,ProductName,productimg, price, discountedPrice, discountPercentage FROM tblproduct WHERE collectionName = 4 order by productId desc";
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

                    str.Append("<div class='col-lg-3 col-md-4 col-sm-6 p-3'>");
                    str.Append("<div class='productbox rounded'>");
                    str.Append("<div class='prodimg'>");
                    str.Append("<img  src='/UploadImage/" + imageArray[0] + "' class='imgproduct' />");
                    str.Append("</div>");
                    str.Append("<a href='aboutProduct?productId=" + productId + "' class='btnname'>");
                    str.Append("<div class='prodis'>");
                    str.Append("<p>" + productName + "</p>");
                    str.Append("<p>Price: <span class='actualprice'>" + actualPrice + " Rs.</span>");
                    str.Append("&nbsp;<span class='discountprice'>" + discountPrice + " Rs.</span></p>");
                    str.Append("<p style='margin-top: -17px'>Discount: <span style='color: red'>" + discountPercentage + "%</span></p>");
                    str.Append("</div>");
                    str.Append("<div class='mb-0' style='text-align:center'>");
                    str.Append("</div>");
                    str.Append("</div>");
                    str.Append("</a>");
                    str.Append("</div>");
                }
                shoesports.InnerHtml = str.ToString();
            }
        }

        protected void lnkracket_Click(object sender, EventArgs e)
        {
            string qry1 = "select collectionId,CollectionName,TotalProduct from tbl_Collections where collectionId=1 ";
            DataTable dt=db.GetAllRecord(qry1);
            string lblcollectionId = string.Empty;

            if (dt.Rows.Count>0)
            {
                 lblcollectionId = dt.Rows[0]["collectionId"].ToString();
            }
            if (!string.IsNullOrEmpty(lblcollectionId))
            {
                Response.Redirect("moreProduct?collectionId=" + lblcollectionId);
            }

        }

        protected void lnkteamsports_Click(object sender, EventArgs e)
        {
            string qry1 = "select collectionId,CollectionName,TotalProduct from tbl_Collections where collectionId=2 ";
            DataTable dt = db.GetAllRecord(qry1);
            string lblcollectionId = string.Empty;

            if (dt.Rows.Count > 0)
            {
                lblcollectionId = dt.Rows[0]["collectionId"].ToString();
            }
            if (!string.IsNullOrEmpty(lblcollectionId))
            {
                Response.Redirect("moreProduct?collectionId=" + lblcollectionId);
            }
        }

        protected void lnkclothes_Click(object sender, EventArgs e)
        {
            string qry1 = "select collectionId,CollectionName,TotalProduct from tbl_Collections where collectionId=3 ";
            DataTable dt = db.GetAllRecord(qry1);
            string lblcollectionId = string.Empty;

            if (dt.Rows.Count > 0)
            {
                lblcollectionId = dt.Rows[0]["collectionId"].ToString();
            }
            if (!string.IsNullOrEmpty(lblcollectionId))
            {
                Response.Redirect("moreProduct?collectionId=" + lblcollectionId);
            }
        }

        protected void lnkshoes_Click(object sender, EventArgs e)
        {
            string qry1 = "select collectionId,CollectionName,TotalProduct from tbl_Collections where collectionId=4 ";
            DataTable dt = db.GetAllRecord(qry1);
            string lblcollectionId = string.Empty;

            if (dt.Rows.Count > 0)
            {
                lblcollectionId = dt.Rows[0]["collectionId"].ToString();
            }
            if (!string.IsNullOrEmpty(lblcollectionId))
            {
                Response.Redirect("moreProduct?collectionId=" + lblcollectionId);
            }
        }

    }
}