<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Addproduct.aspx.cs" Inherits="LaliSports.AdminMaster.Addproduct" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        
        <div class="row row-body">
            <div class="col-lg-3"></div>
            <div class="col-lg-6 mt-3">
                <div>
                    <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                </div>
                <div class="form-group mb-1">
                    <span>Product Name</span>
                    <asp:TextBox ID="txtname" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-group mb-1 d-flex">
                    <div class="col-sm-4 p-1">
                        <span>Price</span>
                        <asp:TextBox ID="txtprice" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-sm-4 p-1">
                        <span>Discount %</span>
                        <asp:TextBox ID="txtpercentage" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-sm-4 p-1">
                        <span>Sell Price</span>
                        <asp:TextBox ID="txtsellprice" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <div class="form-group mb-1 d-flex">
                    <div class="col-sm-8  p-1">
                        <span>Collection Name</span>
                        <asp:DropDownList ID="ddlcollection" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="col-sm-4 p-1">
                        <span>Quantity</span>
                        <asp:TextBox ID="txtquantity" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <div class="form-group mb-1">
                    <span>Discription</span>
                    <asp:TextBox ID="txtdiscription" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                </div>
                <div>
                    <asp:Button ID="btnspc" runat="server" OnClick="btnspc_Click" class="btn btn-outline-primary form-control" Text="➕ Specification" />
                </div>
                <div class="form-group mb-1" id="editor" runat="server">
                    <label>Specificarion</label>
                    <CKEditor:CKEditorControl ID="txtHtml" runat="server" Height="250px" CssClass="form-control"></CKEditor:CKEditorControl>
                </div>
                <div class="form-group mb-1" id="img">
                    <div class="addimg">
                        <span>Image</span>
                        <asp:FileUpload ID="FileUpload" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div style="text-align: end">
                    <button type="button" class="btn btn-info btn-sm" onclick="addTitleContent()">➕ Add More</button>

                </div>

                <div class="form-group row mt-3">
                    <div class="col-lg-3"></div>
                    <div class="col-lg-6">
                        <asp:Button ID="btnaddproduct" runat="server" OnClick="btnaddproduct_Click" CssClass="form-control btn btn-success" Text="Submit" />
                    </div>
                    <div class="col-lg-3"></div>
                </div>
            </div>
            <div class="col-lg-3"></div>
        </div>
    </div>
    <script type="text/javascript">
        function addTitleContent() {
            const container = document.getElementById("img");

            const group = document.createElement("div");
            group.className = "addimg";

            group.innerHTML =
                `<div class="form-group" id="img">
    <div class="addimg">
        <input type="file" name="image" class="form-control mt-2" placeholder="Enter Heading" />
    </div>
</div>
                 `;

            container.appendChild(group);
        }
    </script>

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
