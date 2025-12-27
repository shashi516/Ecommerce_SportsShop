<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="LaliSports.Search" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid py-1 ">
        <div class="row">
            <div style="text-align:end;padding:7px;border-bottom:1px solid gray; box-shadow:2px 2px 2px 2px #f5f5f5">
                <span style="padding:4px;border:1px solid black; background-color:#f5f5f5; margin-right:-6px;font-size:15px">Sort By:</span>
                <asp:DropDownList ID="ddlsortby" runat="server" OnSelectedIndexChanged="ddlsortby_SelectedIndexChanged" AutoPostBack="true" CssClass="form-select-sm" Style="background-color:#f5f5f5;border-radius:0px">
                    <asp:ListItem Value="0">features</asp:ListItem>
                    <asp:ListItem Value="1">Price: Low to high</asp:ListItem>
                    <asp:ListItem Value="2">Price: High to Low</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-lg-12">
                <div class="row">
                    <div class="col-lg-2 col-sm-12">
                    </div>
                    <div class="col-lg-10 col-sm-12 border-start">
                        <asp:Label ID="lblSearchTerm" runat="server" Font-Bold="true" CssClass="text-secondary mb-4 d-block"></asp:Label>
                        <div class="row" runat="server" id="colrow"></div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

