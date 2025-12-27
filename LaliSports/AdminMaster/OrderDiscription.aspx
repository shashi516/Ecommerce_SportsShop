<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster/AdminMaster.Master" AutoEventWireup="true" CodeBehind="OrderDiscription.aspx.cs" Inherits="LaliSports.AdminMaster.OrderDiscription" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="container-fluid">
    <div class="row row-body">
        <div class="table-responsive">
            <asp:Repeater ID="repeater" runat="server">
                <HeaderTemplate>
                    <table id="example" border="1" class="table table-striped table-bordered">
                        <thead>
                            <tr>
                                <th>Sr.No</th>
                                <th>Product Name</th>
                                <th>Product Image</th>
                                <th>Price</th>
                                
                                <th>Quantities</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>

                <ItemTemplate>
                    <tr>
                        <td><%# Container.ItemIndex+1 %></td>

                        <td><%# Eval("ProductName") %>
                            <asp:Label ID="lblbind" runat="server" Text='<%# Eval("productid") %>' Visible="false" ></asp:Label>

                        </td>
                        
                        <td>
                            <img src='/UploadImage/<%# GetFirstImage(Eval("image")) %>' class='img-fluid' alt='Image' width="100" />
                        </td>
                        <td><%# string.Format("{0:f2}", Eval("Totalprice")) %></td>
                        <td><%# Eval("Quantiy") %></td>
                       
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
