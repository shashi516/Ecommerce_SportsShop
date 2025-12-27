using LaliSports.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports.AdminMaster
{
    public partial class AllCostumers : System.Web.UI.Page
    {
        DatabaseManager db=new DatabaseManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                AdminMaster master = (AdminMaster)this.Master;
                if (master != null)
                {
                    master.PageTitle = "All Costumers";
                }
                fillCostumer();

            }
        }
        protected void fillCostumer()
        {
            string qry = "select * from User_master";
            DataTable dt = db.GetAllRecord(qry);
            if(dt.Rows.Count > 0 )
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
    }
}