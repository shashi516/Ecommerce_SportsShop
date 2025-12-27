<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true" CodeBehind="ViewOrderItemDetails.aspx.cs" Inherits="LaliSports.ViewOrderItemDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="conainer-fluid">
        <div class="row justify-content-center">
            <div class="col-lg-9 col-sm-10 bg-light mt-3">
                <div class="justify-content-between">
                    <span>Order No:<asp:Label ID="lblorderno" runat="server"></asp:Label></span>
                    <span>Order Date:
                        <asp:Label ID="lbldate" runat="server"></asp:Label></span>
                </div>
            </div>
            <div class="col-lg-9 col-sm-10 bg-light mt-2 d-flex">
                <div class="d-flex">
                    <asp:Image ID="image" runat="server" Width="200" />
                </div>
                <div style="margin-left:50px">
                    <h4>
                        <asp:Label ID="lblname" runat="server"></asp:Label>
                    </h4>
                    <span>
                        <asp:Label ID="lblprice" runat="server"></asp:Label>
                    </span><br />
                    <span>
                        Qty.<asp:Label ID="lblquantity" runat="server"></asp:Label>
                    </span><br />
                    <span>
                        Payable Price: <asp:Label ID="lbltotalprice" runat="server"></asp:Label>
                    </span>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
