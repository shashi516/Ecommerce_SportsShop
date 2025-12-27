<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster/AdminMaster.Master" AutoEventWireup="true" CodeBehind="EditProduct.aspx.cs" Inherits="LaliSports.AdminMaster.EditProduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row row-body">
            <div class="col-lg-12 mt-3">
                <div>
                    <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                </div>
                <div class="form-group mb-1">
                    <span>Product Name</span>
                    <asp:TextBox ID="txtname" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-group mb-1 d-flex">
                    <div class="col-sm-6 p-1">
                        <span>Price</span>
                        <asp:TextBox ID="txtprice" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-sm-6 p-1">
                        <span>Discount %</span>
                        <asp:TextBox ID="txtpercentage" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>      
                </div>
                <div class="form-group mb-1 d-flex">
                    <div class="col-sm-6 p-1">
                        <span>Sell Price</span>
                        <asp:TextBox ID="txtsellprice" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-sm-6 p-1">
                        <span>Quantity</span>
                        <asp:TextBox ID="txtquantity" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <div class="form-group row mt-3">
                    <div class="col-lg-3"></div>
                    <div class="col-lg-6">
                        <asp:Button ID="btnaddproduct" runat="server" OnClick="btnaddproduct_Click" CssClass="form-control btn btn-success" Text="Update" />
                    </div>
                    <div class="col-lg-3"></div>
                </div>
            </div>
            <div class="col-lg-3"></div>
        </div>
    </div>
    <script>

    function calculateSellPrice() {
        var price = parseFloat($('#<%= txtprice.ClientID %>').val());
        var discountPercentage = parseFloat($('#<%= txtpercentage.ClientID %>').val());

        if (!isNaN(price) && !isNaN(discountPercentage)) {
            var sellPrice = price - (price * (discountPercentage / 100));

            $('#<%= txtsellprice.ClientID %>').val(sellPrice.toFixed(2));
        } else {
            $('#<%= txtsellprice.ClientID %>').val('');
        }   
    }

    $('#<%= txtprice.ClientID %>').on('input', calculateSellPrice);
    $('#<%= txtpercentage.ClientID %>').on('input', calculateSellPrice);
    </script>
</asp:Content>
