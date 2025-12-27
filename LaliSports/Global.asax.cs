using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;

namespace LaliSports
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            ScriptManager.ScriptResourceMapping.AddDefinition(
     "jquery",
     new ScriptResourceDefinition
     {
         Path = "https://code.jquery.com/jquery-3.7.1.min.js",
         DebugPath = "https://code.jquery.com/jquery-3.7.1.js",
         CdnSupportsSecureConnection = true,
         LoadSuccessExpression = "window.jQuery"
     }
 );
            RegisterRoutes(RouteTable.Routes);
        }

        void RegisterRoutes(RouteCollection routes)
        {
            routes.MapPageRoute("", "home", "~/Default.aspx");
            routes.MapPageRoute("", "aboutProduct", "~/productDiscription.aspx");
            routes.MapPageRoute("", "Search", "~/Search.aspx");
            routes.MapPageRoute("", "moreProduct", "~/allProducts.aspx");
            routes.MapPageRoute("", "register", "~/Registration.aspx");
            routes.MapPageRoute("", "login", "~/Login.aspx");
            routes.MapPageRoute("", "profile", "~/userProfile.aspx");
            routes.MapPageRoute("", "logout", "~/logout.aspx");
            routes.MapPageRoute("", "cart", "~/Cart.aspx");
            routes.MapPageRoute("", "Orders", "~/Oders.aspx");
            routes.MapPageRoute("", "ViewOrderItemDetails", "~/ViewOrderItemDetails.aspx");

            //AdminMaster 
            routes.MapPageRoute("", "admin/addproduct", "~/AdminMaster/Addproduct.aspx");
            routes.MapPageRoute("", "admin/dashboard", "~/AdminMaster/Default.aspx");
            routes.MapPageRoute("", "admin/allproduct", "~/AdminMaster/AllProducts.aspx");
            routes.MapPageRoute("", "admin/editproduct", "~/AdminMaster/EditProduct.aspx");
            routes.MapPageRoute("", "admin/login", "~/AdminMaster/Login.aspx");
            routes.MapPageRoute("", "admin/costumers", "~/AdminMaster/AllCostumers.aspx");
            routes.MapPageRoute("", "admin/manageCollection", "~/AdminMaster/ManageCollection.aspx");
            routes.MapPageRoute("", "admin/OrderList", "~/AdminMaster/OrderList.aspx");
            routes.MapPageRoute("", "admin/OrderDiscription", "~/AdminMaster/OrderDiscription.aspx");


        }
    }
}