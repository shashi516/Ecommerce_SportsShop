<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true" CodeBehind="allProducts.aspx.cs" Inherits="LaliSports.allProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="d-flex justify-content-between" style="border-bottom: 1px solid gray; box-shadow: 2px 2px 2px 2px #f5f5f5">
                    <h1>
                        <asp:Label ID="lbltitle" runat="server"></asp:Label>
                    </h1>
                    <div style="margin-top:15px">
                        <span style="padding: 4px; border: 1px solid black; background-color: #f5f5f5; margin-right: -6px; font-size: 15px">Sort By:</span>
                        <asp:DropDownList ID="ddlsortby" runat="server" OnSelectedIndexChanged="ddlsortby_SelectedIndexChanged" AutoPostBack="true"  CssClass="form-select-sm" Style="background-color: #f5f5f5; border-radius: 0px">
                            <asp:ListItem Value="0">features</asp:ListItem>
                            <asp:ListItem Value="1">Price: Low to high</asp:ListItem>
                            <asp:ListItem Value="2">Price: High to Low</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row bg-light">
                    <div class="col-lg-12 px-4">
                        <div class="row" id="colrow" runat="server">
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
