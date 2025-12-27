using LaliSports.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports.AdminMaster
{
    public partial class Addproduct : System.Web.UI.Page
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
                        master.PageTitle = "Add Product";
                    }
                    fillcollection();
                    editor.Visible = false;
                }
            }
            else
            {
                Response.Redirect("/admin/login");
            }
        }
        protected void fillcollection()
        {
            string qry = "select * from tbl_Collections";
            DataTable dt=db.GetAllRecord(qry);
            ddlcollection.DataSource = dt;
            ddlcollection.DataTextField = "CollectionName";
            ddlcollection.DataValueField = "collectionId";
            ddlcollection.DataBind();
            ddlcollection.Items.Insert(0, new ListItem("Select-collection", "0"));
        }
        protected bool validation()
        {
            if (txtname.Text == "")
            {
                lblMsg.Text = "Enter Name..!";
                txtname.Focus();
                return false;
            }
            if (txtprice.Text == "")
            {
                lblMsg.Text = "Enter Price..!";
                txtprice.Focus();
                return false;
            }
            if (txtpercentage.Text == "")
            {
                lblMsg.Text = "Enter % Discounts..!";
                txtpercentage.Focus();
                return false;
            }
            if (ddlcollection.SelectedValue == "0")
            {
                lblMsg.Text = "Select Collection name..!";
                ddlcollection.Focus();
                return false;
            }
            if (txtdiscription.Text == "") 
            {
                lblMsg.Text = "Enter Discription..!";
                txtdiscription.Focus();
                return false;
            }
            lblMsg.Text = "";
            return true;
            
        }

        protected void btnaddproduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (validation())
                {
                    string allImagePaths = string.Empty;

                    
                    for (int i = 0; i < Request.Files.Count; i++)
                    {
                        HttpPostedFile file = Request.Files[i];

                       
                        if (file.ContentLength > 0 && !string.IsNullOrEmpty(file.FileName))
                        {
                            string fileName = Path.GetFileName(file.FileName);
                            string savePath = Server.MapPath("~/UploadImage/") + fileName;
                            file.SaveAs(savePath);

                            
                            if (!string.IsNullOrEmpty(allImagePaths))
                            {
                                allImagePaths += "," + fileName; 
                            }
                            else
                            {
                                allImagePaths = fileName; 
                            }
                        }
                    }

                    
                    if (string.IsNullOrEmpty(allImagePaths))
                    {
                        lblMsg.Text = "Please upload at least one image.";
                        return;
                    }
                    string productDescription = txtHtml.Text;

                    string strsp = "sp_addProduct";
                    SqlParameter[] insObj = new SqlParameter[10];

                    insObj[0] = new SqlParameter("@productname", SqlDbType.VarChar, 100);
                    insObj[0].Value = txtname.Text.Trim();
                    
                    insObj[1] = new SqlParameter("@image", SqlDbType.VarChar, 1000);
                    insObj[1].Value = allImagePaths;

                    insObj[2] = new SqlParameter("@price", SqlDbType.Money);
                    insObj[2].Value = txtprice.Text.Trim();

                    insObj[3] = new SqlParameter("@sellprice", SqlDbType.Money);
                    insObj[3].Value = txtsellprice.Text.Trim();

                    insObj[4] = new SqlParameter("@dispercente", SqlDbType.Int, 4);
                    insObj[4].Value = txtpercentage.Text.Trim();

                    insObj[5] = new SqlParameter("@discription", SqlDbType.VarChar, 2000);
                    insObj[5].Value = txtdiscription.Text.Trim();

                    insObj[6] = new SqlParameter("@collection", SqlDbType.VarChar, 50);
                    insObj[6].Value = ddlcollection.SelectedValue;

                    insObj[7] = new SqlParameter("@quantity", SqlDbType.Int, 4);
                    insObj[7].Value = txtquantity.Text.Trim();

                    insObj[8] = new SqlParameter("@specification", SqlDbType.VarChar, 2000);
                    insObj[8].Value = productDescription;

                    insObj[9] = new SqlParameter("@intRes", SqlDbType.Int, 4);
                    insObj[9].Direction = ParameterDirection.Output;

                    int Res = db.InsertUpdateAndDelete(insObj, strsp);

                    if (Res > 0)
                    {
                        lblMsg.Text = "Product added successfully!";
                    }
                    else
                    {
                        lblMsg.Text = "Failed to add product. Please try again.";
                    }
                }
                else
                {
                    lblMsg.Text = "All fields are required!";
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = ex.Message;
            }
        }

        protected void btnspc_Click(object sender, EventArgs e)
        {
            editor.Visible = true;
        }
    }
}