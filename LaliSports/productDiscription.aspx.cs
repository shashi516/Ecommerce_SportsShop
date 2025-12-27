    using LaliSports.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports
{
    public partial class productDiscription : System.Web.UI.Page
    {
        DatabaseManager db = new DatabaseManager();
        string constr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MaxReg"] == null)
            {
             btnaddcart.Enabled = false;
            }
            if (!IsPostBack)
            {
                int productId = Convert.ToInt32(Request.QueryString["productId"]);
                fillrecord(productId);
                fillSpecification(productId);
                fillDetails(productId);
                lblspecification.Visible = false;
                ltreview.Visible = false;
            }
        }

        protected void fillrecord(int productId)
        {
            string qry = "SELECT productId, ProductName,productimg, price, discountedPrice, discountPercentage, Discription, Details, Quantity, collectionName FROM tblproduct WHERE productId =" + productId;
            DataTable dt = db.GetAllRecord(qry);

            if (dt.Rows.Count > 0)
            {
                lblname.Text = dt.Rows[0]["ProductName"].ToString();
                lblsellprice.Text = Convert.ToDecimal(dt.Rows[0]["discountedPrice"]).ToString("F2");
                lblmrp.Text = Convert.ToDecimal(dt.Rows[0]["price"]).ToString("F2");
                lblpercentage.Text = dt.Rows[0]["discountPercentage"].ToString();
                lbldiscription.Text= dt.Rows[0]["Discription"].ToString();


                StringBuilder str = new StringBuilder();
                StringBuilder str1 = new StringBuilder();
                string imagePaths = dt.Rows[0]["productimg"].ToString();
                string[] imageArray = imagePaths.Split(',');

        
                for (int i = 0; i < imageArray.Length; i++)
                {
                    string imagePath = "/UploadImage/" + imageArray[i];

            
                    if (i == 0) 
                    {
                        str.Append("<div class='carousel-item active'>");
                    }
                    else
                    {
                        str.Append("<div class='carousel-item'>");
                    }

                 
                    str.Append($"<img src='{imagePath}' class='d-block img-crousel' alt='Product Image {i + 1}'>");
                    str.Append("</div>");
                }
                carouselImages.InnerHtml = str.ToString();

                for (int i = 0; i < imageArray.Length; i++)
                {
                    string allpaths = "/UploadImage/" + imageArray[i];

                    str1.Append($"<img src='{allpaths}' class='allimg' alt='Product Image {i + 1}'>");
                }
                thumbnailContainer.InnerHtml = str1.ToString();
                string collectionName = dt.Rows[0]["collectionName"].ToString();
                LoadRelatedProducts(productId, collectionName);
            }

        }
        protected void fillSpecification(int productId)
        {
            string qry = "select Specification,productId from tbl_productSpecification where productId=" + productId;
            DataTable dt = db.GetAllRecord(qry);
         
            if(dt.Rows.Count > 0)
            {
                string content = dt.Rows[0]["Specification"].ToString();
                content = content.Replace("\r\n", "<br />").Replace("\n", "<br />");
                lblspecification.Text = content;
            }
        }
        protected void fillDetails(int productId)
        {
            string qry = "select Details from tblproduct where productId=" + productId;
            DataTable dt=db.GetAllRecord(qry);
            if(dt.Rows.Count > 0)
            {
                Details.Text = dt.Rows[0]["Details"].ToString();
            }
        }

        protected void btndetails_Click(object sender, EventArgs e)
        {
            SetActiveButton(btndetails);
            ltreview.Visible=false;
            lblspecification.Visible=false;
            Details.Visible=true;
        }

        protected void btnspecification_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnspecification);
            ltreview.Visible=false;
            Details.Visible=false;
            lblspecification.Visible=true;
        }
        private void SetActiveButton(Button activeButton)
        {
           
            btndetails.CssClass = "btn1";   
            btnspecification.CssClass = "btn1";
            btnReview.CssClass = "btn1";

            activeButton.CssClass = "btn1 active";
        }
        private void LoadRelatedProducts(int currentProductId, string collectionName)
        {
            string qry = $@"
            select productId, ProductName, productimg, price, discountedPrice, discountPercentage 
            FROM tblproduct 
            WHERE collectionName = '{collectionName}' AND productId <> {currentProductId}";

            DataTable related = db.GetAllRecord(qry);

            if (related.Rows.Count > 0)
            {
                StringBuilder html = new StringBuilder();

                foreach (DataRow row in related.Rows)
                {
                    string productId = row["productId"].ToString();
                    string productName = row["ProductName"].ToString();
                    string actualPrice = Convert.ToDecimal(row["price"]).ToString("F2");
                    string discountPrice = Convert.ToDecimal(row["discountedPrice"]).ToString("F2");
                    string discountPercentage = row["discountPercentage"].ToString();
                    string imageArray = row["productimg"].ToString().Split(',')[0]; // first image only

                    html.Append("<div class='col-sm-6 col-lg-3 col-md-4 p-3'>");
                    html.Append("<div class='productbox rounded'>");
                    html.Append($"<div class='prodimg'><img src='/UploadImage/{imageArray}' class='imgproduct' /></div>");
                    html.Append($"<a href='aboutProduct?productId={productId}' class='btnname'>");
                    html.Append("<div class='prodis'>");
                    html.Append($"<p>{productName}</p>");
                    html.Append($"<p>Price: <span class='actualprice'>{actualPrice} Rs.</span>");
                    html.Append($"&nbsp;<span class='discountprice'>{discountPrice} Rs.</span></p>");
                    html.Append($"<p style='margin-top: -17px'>Discount: <span style='color: red'>{discountPercentage}%</span></p>");
                    html.Append("</div></a></div></div>");
                }

                relatedProducts.InnerHtml = html.ToString();
            }
            else
            {
                relatedProducts.InnerHtml = "<p>No related products found.</p>";
            }
        }

        protected void btnaddcart_Click(object sender, EventArgs e)
        {
            try
            {
                string Spqry = "sp_addCart";
                int productId = Convert.ToInt32(Request.QueryString["productId"]);
                string Regno = Session["MaxReg"].ToString();

                SqlParameter[] objcart = new SqlParameter[3];

                objcart[0] = new SqlParameter("@productId", SqlDbType.Int, 4);
                objcart[0].Value = productId;

                objcart[1] = new SqlParameter("@regno", SqlDbType.Int, 4);
                objcart[1].Value = Regno;

                objcart[2] = new SqlParameter("@intRes", SqlDbType.Int, 4);
                objcart[2].Direction = ParameterDirection.Output;

                int Res = db.InsertUpdateAndDelete(objcart, Spqry);
                if (Res > 0)
                {
                    lblmsg.Text = " ✔️ Added";
                    lblmsg.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblmsg.Text = "Error During add to cart";
                }
            }
            catch(Exception ex)
            {
                lblmsg.Text = ex.Message;
            }
        }
    }
}
