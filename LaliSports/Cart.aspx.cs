using LaliSports.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports
{
    public partial class Cart : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;
        DatabaseManager db=new DatabaseManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MaxReg"] == null)
            {
                Response.Redirect("home");
                return;
            }

            if (!IsPostBack)
            {
                BindCartItems();
                filladd();
                paymodecontainer.Visible = false;
                btnBuy.Visible = true;
            }
        }
        protected void filladd()
        {
            string qry = "select * from User_master where Regno=" + Session["MaxReg"];
            DataTable dt=db.GetAllRecord(qry);
            if(dt != null )
            {
                lbladd.Text = dt.Rows[0]["Address"].ToString();
            }
            else
            {
                lbladd.Text = "add Address";
            }
        }

        private void BindCartItems()
        {
            int regno = Convert.ToInt32(Session["MaxReg"]);
            DataTable dt = GetCartDataFromDB(regno);

            // Store in session for later use
            Session["Data"] = dt;

            rptCart.DataSource = dt;
            rptCart.DataBind();

            if (dt.Rows.Count > 0)
            {
                decimal total = dt.AsEnumerable()
                    .Sum(row => Convert.ToDecimal(row["discountedPrice"]) * Convert.ToInt32(row["cartquantity"]));

                lbltotal.Text = total.ToString("F2");
                decimal totalitem = dt.AsEnumerable()
              .Sum(row => Convert.ToDecimal(Convert.ToInt32(row["cartquantity"])));
                lbltotalitem.Text = totalitem.ToString();
                decimal price = dt.AsEnumerable()
               .Sum(row => Convert.ToDecimal(row["price"]) * Convert.ToInt32(row["cartquantity"]));

                lblprice.Text = price.ToString("F2");
                decimal discount = price - total;
                decimal actualdis = (discount / price) * 100;
                lbldiscount.Text = actualdis.ToString("f1") + "%";
                cart.Visible = true;
                emptycart.Visible = false;
            }
            else
            {
                emptycart.Visible = true;
                cart.Visible = false;
            }
        }

        private DataTable GetCartDataFromDB(int regno)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("sp_getcart", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@regno", regno);
                da.Fill(dt);
            }

            return dt;
        }

        protected string GetFirstImage(object imagePaths)
        {
            if (imagePaths == null)
                return "default.jpg";

            string[] imgs = imagePaths.ToString().Split(',');
            return imgs.Length > 0 ? imgs[0] : "default.jpg";
        }

        protected void rptCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (Session["Data"] == null)
                return;

            DataTable dt = (DataTable)Session["Data"];
            string productId = e.CommandArgument.ToString();

            if (e.CommandName == "DLT")
            {
                try
                {
                    int regNo = Convert.ToInt32(Session["MaxReg"]);

                    string connStr = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand("delete from Cart where productId=@productId and Regno=@regNo", con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);
                        cmd.Parameters.AddWithValue("@productId", productId);

                        con.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                           
                            lbltotal.Text = "Item removed successfully.";
                        }
                        else
                        {
                            lbltotal.Text = "Item not found or already deleted.";
                        }
                        BindCartItems();
                    }
                }
                catch (Exception ex)
                {
                    lbltotal.Text = "Error during deletion: " + ex.Message;
                }

               
            }
            else if (e.CommandName == "Incr" || e.CommandName == "decr")
            {
                TextBox tb = (TextBox)e.Item.FindControl("txtqty");
                Label lblprice = (Label)e.Item.FindControl("lblTotal");
                Label lblDp = (Label)e.Item.FindControl("lbldp");

                decimal dp = Convert.ToDecimal(lblDp.Text);
                int qty = Convert.ToInt32(tb.Text);

                if (e.CommandName == "Incr")
                    qty++;
                else if (qty > 1)
                    qty--;

                tb.Text = qty.ToString();
                decimal itemTotal = qty * dp;
                lblprice.Text = itemTotal.ToString("F2");

                // Update quantity in DataTable
                DataRow row = dt.AsEnumerable()
                                .FirstOrDefault(r => r["productId"].ToString() == productId);
                if (row != null)
                    row["cartquantity"] = qty;

                Session["Data"] = dt;
                UpdateTotalLabel(dt);
            }
        }

        private void UpdateTotalLabel(DataTable dt)
        {
            if (dt.Rows.Count == 0)
            {
                lbltotal.Text = "Your cart is empty";
                return;
            }
      

            decimal total = dt.AsEnumerable()
                .Sum(row => Convert.ToDecimal(row["discountedPrice"]) * Convert.ToInt32(row["cartquantity"]));

            lbltotal.Text = total.ToString("F2");
            decimal totalitem = dt.AsEnumerable()
                .Sum(row => Convert.ToDecimal(Convert.ToInt32(row["cartquantity"])));
            lbltotalitem.Text = totalitem.ToString();

            decimal price = dt.AsEnumerable()
                .Sum(row => Convert.ToDecimal(row["price"]) * Convert.ToInt32(row["cartquantity"]));

            lblprice.Text = price.ToString("F2");
        
            decimal discount = price-total;
            decimal actualdis = (discount / price) * 100;
            lbldiscount.Text = actualdis.ToString("f1") + "%";

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string qry = "sp_EditOrderAdd";

            SqlParameter[] EditAdd = new SqlParameter[6];

            EditAdd[0] = new SqlParameter("@landmark", SqlDbType.VarChar, 100);
            EditAdd[0].Value = Landmark.Text.Trim();
            EditAdd[1] = new SqlParameter("@add", SqlDbType.VarChar, 100);
            EditAdd[1].Value = address.Text.Trim();
            EditAdd[2] = new SqlParameter("@mobile", SqlDbType.BigInt, 8);
            EditAdd[2].Value = Mobile.Text.Trim();
            EditAdd[3] = new SqlParameter("@pin", SqlDbType.VarChar, 100);
            EditAdd[3].Value = Pin.Text.Trim();
            EditAdd[4] = new SqlParameter("@regno", Session["MaxReg"]);
            EditAdd[5] = new SqlParameter("@intRes", SqlDbType.Int, 4);
            EditAdd[5].Direction = ParameterDirection.Output;

            int Res = db.InsertUpdateAndDelete(EditAdd, qry);
            if (Res > 0)
            {
                lblmsg.Text = "Successfully updated";
            }
            filladd();
        }

        protected void btnBuy_Click(object sender, EventArgs e)
        {
            paymodecontainer.Visible = true;
            btnBuy.Visible=false;
        }
        public static string GenerateRandomOrderID()
        {
            Random rand = new Random();
            int number = rand.Next(100000, 999999);
            return "ORD" + number.ToString();
        }


        protected void btnplaceorder_Click(object sender, EventArgs e)
        {
            try
            {
                string orderNo = GenerateRandomOrderID();
                int regno = Convert.ToInt32(Session["MaxReg"]);
                DataTable dt = (DataTable)Session["Data"];

                if (dt == null || dt.Rows.Count == 0)
                {
                    lbltotal.Text = "Your cart is empty.";
                    return;
                }

                // Calculate totals
                decimal totalAmount = dt.AsEnumerable()
                    .Sum(r => Convert.ToDecimal(r["price"]) * Convert.ToInt32(r["cartquantity"]));

                decimal finalAmount = dt.AsEnumerable()
                    .Sum(r => Convert.ToDecimal(r["discountedPrice"]) * Convert.ToInt32(r["cartquantity"]));

                decimal discountAmount = totalAmount - finalAmount;

                int totalQuantity = dt.AsEnumerable()
                    .Sum(r => Convert.ToInt32(r["cartquantity"]));

                int result = 0;

                foreach (DataRow row in dt.Rows)
                {
                    SqlParameter[] prms = new SqlParameter[10];

                   decimal totalitemprice= Convert.ToDecimal(row["discountedPrice"]) * Convert.ToInt32(row["cartquantity"]);

                    prms[0] = new SqlParameter("@productid",SqlDbType.Int,4);
                    prms[0].Value = Convert.ToInt32(row["productId"]);
                    prms[1] = new SqlParameter("@productName",SqlDbType.VarChar,200);
                    prms[1].Value = row["productName"].ToString();
                    prms[2] = new SqlParameter("@orderid", SqlDbType.VarChar,50);
                    prms[2].Value = orderNo;
                    prms[3] = new SqlParameter("@itemprice", SqlDbType.Decimal);
                    prms[3].Value = row["discountedPrice"];
                    prms[4] = new SqlParameter("@itempricetotal", SqlDbType.Decimal);
                    prms[4].Value = totalitemprice;
                    prms[5] = new SqlParameter("@quantityitem",SqlDbType.Int,4 );
                    prms[5].Value =Convert.ToInt32(row["cartquantity"]);
                    prms[6] = new SqlParameter("@regno", SqlDbType.Int, 4);
                    prms[6].Value = regno;
                    prms[7] = new SqlParameter("@paymode", SqlDbType.VarChar, 100);
                    prms[7].Value = rdopaymode.SelectedValue;
                    prms[8] = new SqlParameter("@discount", SqlDbType.Decimal);
                    prms[8].Value = totalAmount;
                    prms[9] = new SqlParameter("@intRes", SqlDbType.Int, 4);
                    prms[9].Direction =ParameterDirection.Output;
                  

                    result = db.InsertUpdateAndDelete(prms, "sp_itemplaceorder");
                }

                if (result > 0)
                {
                    lblplaceorder.Text = "Order placed successfully. Order No: " + ViewState["OrderId"];


                    Session["Data"] = null;
                    BindCartItems();
                }
                else
                {
                    lblplaceorder.Text = "Order failed!";
                }
            }
            catch(Exception ex)
            {
                lblplaceorder.Text = ex.Message;
            }
        }

    }
}
