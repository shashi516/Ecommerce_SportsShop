using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports
{
    public partial class Search : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string searchTerm = Request.QueryString["query"];
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    lblSearchTerm.Text = "Results for: " + Server.HtmlEncode(searchTerm);
                    LoadSearchResults(searchTerm);
                }
                else
                {
                    lblSearchTerm.Text = "No search term provided.";
                }
            }
        }
        private void LoadSearchResults(string searchTerm)
        {
            string connStr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;

            string query = @"
                SELECT 
                    p.ProductId, p.ProductName, p.productimg, p.price, 
                    p.discountedPrice, p.discountPercentage, p.collectionName, 
                    p.Quantity, p.Discription, s.Specification
                FROM tblproduct p
                LEFT JOIN tbl_productSpecification s ON p.ProductId = s.productId
                WHERE 
                    p.ProductName LIKE @Search OR
                    p.collectionName LIKE @Search OR
                    p.Discription LIKE @Search OR
                    s.Specification LIKE @Search";

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);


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

                            
                            string imageSrc = "/UploadImage/" + (imageArray.Length > 0 ? imageArray[0] : "default.jpg");

                            str.Append("<a href='aboutProduct?productId=" + productId + "' class='btnname'>");
                            str.Append("<div class='card h-100 shadow-sm border-0 hover-effect'>");
                            str.Append("<div class=row g-0 align-items-center p-2>");
                            str.Append("<div class='col-sm-3 text-center p-2' style='background-color:#f7f7f7;'>");
                            str.Append("<img src='" + imageSrc + "' class='card-img-top img-fluid rounded product-image' alt='Product Image' />");
                            str.Append("</div>");
                            str.Append("<div class='col-sm-9 card-body p-2'>");
                            str.Append("<h5 class='card-title mb-1'>" + productName + "</h5>");
                            str.Append("<p class='mb-1 text-muted'>M.R.P: ₹<del>" + actualPrice + "</del></p>");
                            str.Append("<p class='mb-1 fw-bold'>Discounted: ₹" + discountPrice + "</p>");
                            str.Append("<p class='mb-0 text-danger'>Save: " + discountPercentage + "%</p>");
                            str.Append("</div>");
                            str.Append("</div>");
                            str.Append("</div>");
                            str.Append("</a>");

                        }
                        colrow.InnerHtml = str.ToString();
                    }
                }
            }
        }

        protected void ddlsortby_SelectedIndexChanged(object sender, EventArgs e)
        {
            string searchTerm = Request.QueryString["query"];
            lblSearchTerm.Text = "Results for: " + Server.HtmlEncode(searchTerm);
            if (ddlsortby.SelectedValue == "0")
            {
               
                LoadSearchResults(searchTerm);
            }
            if (ddlsortby.SelectedValue == "1")
            {
                string connStr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;

                string query = @"
                SELECT 
                    p.ProductId, p.ProductName, p.productimg, p.price, 
                    p.discountedPrice, p.discountPercentage, p.collectionName, 
                    p.Quantity, p.Discription, s.Specification
                FROM tblproduct p
                LEFT JOIN tbl_productSpecification s ON p.ProductId = s.productId
                WHERE 
                    p.ProductName LIKE @Search OR
                    p.collectionName LIKE @Search OR
                    p.Discription LIKE @Search OR
                    s.Specification LIKE @Search order by discountedPrice asc ";

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);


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


                                string imageSrc = "/UploadImage/" + (imageArray.Length > 0 ? imageArray[0] : "default.jpg");

                                str.Append("<a href='aboutProduct?productId=" + productId + "' class='btnname'>");
                                str.Append("<div class='card h-100 shadow-sm border-0 hover-effect'>");
                                str.Append("<div class=row g-0 align-items-center p-2>");
                                str.Append("<div class='col-sm-3 text-center p-2' style='background-color:#f7f7f7;'>");
                                str.Append("<img src='" + imageSrc + "' class='card-img-top img-fluid rounded product-image' alt='Product Image' />");
                                str.Append("</div>");
                                str.Append("<div class='col-sm-9 card-body p-2'>");
                                str.Append("<h5 class='card-title mb-1'>" + productName + "</h5>");
                                str.Append("<p class='mb-1 text-muted'>M.R.P: ₹<del>" + actualPrice + "</del></p>");
                                str.Append("<p class='mb-1 fw-bold'>Discounted: ₹" + discountPrice + "</p>");
                                str.Append("<p class='mb-0 text-danger'>Save: " + discountPercentage + "%</p>");
                                str.Append("</div>");
                                str.Append("</div>");
                                str.Append("</div>");
                                str.Append("</a>");

                            }
                            colrow.InnerHtml = str.ToString();
                        }
                    }
                }
            }
            if (ddlsortby.SelectedValue == "2")
            {
                string connStr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;

                string query = @"
                SELECT 
                    p.ProductId, p.ProductName, p.productimg, p.price, 
                    p.discountedPrice, p.discountPercentage, p.collectionName, 
                    p.Quantity, p.Discription, s.Specification
                FROM tblproduct p
                LEFT JOIN tbl_productSpecification s ON p.ProductId = s.productId
                WHERE 
                    p.ProductName LIKE @Search OR
                    p.collectionName LIKE @Search OR
                    p.Discription LIKE @Search OR
                    s.Specification LIKE @Search order by discountedPrice desc ";

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);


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


                                string imageSrc = "/UploadImage/" + (imageArray.Length > 0 ? imageArray[0] : "default.jpg");

                                str.Append("<a href='aboutProduct?productId=" + productId + "' class='btnname'>");
                                str.Append("<div class='card h-100 shadow-sm border-0 hover-effect'>");
                                str.Append("<div class=row g-0 align-items-center p-2>");
                                str.Append("<div class='col-sm-3 text-center p-2' style='background-color:#f7f7f7;'>");
                                str.Append("<img src='" + imageSrc + "' class='card-img-top img-fluid rounded product-image' alt='Product Image' />");
                                str.Append("</div>");
                                str.Append("<div class='col-sm-9 card-body p-2'>");
                                str.Append("<h5 class='card-title mb-1'>" + productName + "</h5>");
                                str.Append("<p class='mb-1 text-muted'>M.R.P: ₹<del>" + actualPrice + "</del></p>");
                                str.Append("<p class='mb-1 fw-bold'>Discounted: ₹" + discountPrice + "</p>");
                                str.Append("<p class='mb-0 text-danger'>Save: " + discountPercentage + "%</p>");
                                str.Append("</div>");
                                str.Append("</div>");
                                str.Append("</div>");
                                str.Append("</a>");

                            }
                            colrow.InnerHtml = str.ToString();
                        }
                    }
                }
            }
        }
    }
}