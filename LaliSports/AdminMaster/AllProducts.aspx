<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster/AdminMaster.Master" AutoEventWireup="true" CodeBehind="AllProducts.aspx.cs" Inherits="LaliSports.AdminMaster.AllProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row row-body">
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlcollection" runat="server" OnSelectedIndexChanged="ddlcollection_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                </asp:DropDownList>
            </div>
        </div>
        <div class="row row-body">
            <div class="table-responsive">
                <asp:Repeater ID="repeater" runat="server">
                    <HeaderTemplate>
                        <table id="example" border="1" class="table table-striped table-bordered">
                            <thead>
                                <tr>
                                    <th>Sr.No</th>
                                    <th>Product Name</th>
                                    <th>ProductId</th>
                                    <th>Product Image</th>
                                    <th>Price</th>
                                    <th>Discounted Price</th>
                                    <th>Discounted Percentage</th>
                                    <th>Quantities</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>

                    <ItemTemplate>
                        <tr>
                            <td><%# Container.ItemIndex+1 %></td>

                            <td><%# Eval("ProductName") %></td>
                            <td>
                                <asp:Label ID="lblbind" runat="server" Text='<%# Eval("productId") %>'></asp:Label>
                            </td>
                            <td>
                                <img src='/UploadImage/<%# GetFirstImage(Eval("productimg")) %>' class='img-fluid' alt='Image' width="50" />
                            </td>
                            <td><%# string.Format("{0:f2}", Eval("price")) %></td>
                            <td><%# string.Format("{0:F2}", Eval("discountedPrice")) %></td>
                            <td><%# Eval("discountPercentage") %> %</td>
                            <td><%# Eval("Quantity") %></td>
                            <td class="d-flex gap-1">
                                <asp:LinkButton ID="lnkedit" runat="server" OnClick="lnkedit_Click" CssClass="btn btn-sm btn-outline-info"><i class="fa fa-edit"></i></asp:LinkButton>
                                <asp:LinkButton ID="btndel" runat="server" OnClick="btndel_Click" OnClientClick="return confirm('Are you sure you want to delete this product?')" CssClass="btn btn-sm btn-outline-danger"><i class="fa fa-trash"></i></asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </tbody>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>
