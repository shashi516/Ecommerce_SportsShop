using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaliSports.AdminMaster
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        public string PageTitle
        {
            get { return lbltitle.Text; }
            set { lbltitle.Text = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
               
            }
        }

    }
}