<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster/AdminMaster.Master" AutoEventWireup="true" CodeBehind="AllCostumers.aspx.cs" Inherits="LaliSports.AdminMaster.AllCostumers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row row-body">
    <div class="table-responsive">
        <asp:Repeater ID="repeater" runat="server">
            <HeaderTemplate>
                <table id="example" border="1" class="table table-striped table-bordered">
                    <thead>
                        <tr>
                            <th>Sr.No</th>
                            <th>Name</th>
                            <th>Email</th>
                            <th>Phone</th>
                            <th>Address</th>
                            <th>Action</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>

            <ItemTemplate>
                <tr>
                    <td><%# Container.ItemIndex+1 %></td>

                    <td>
                        <%#Eval("userName") %>
                        <asp:Label ID="lblbind" runat="server" Text='<%# Eval("Regno") %>' Visible="false"></asp:Label>
                    </td>
                    <td>
                        <%#Eval("Email") %>

                    </td>
                    <td>
                        <%#Eval("Phone") %>

                    </td>
                    <td>
                        <%#Eval("Address") %>

                    </td>
                    <td class="d-flex gap-1">
                        <asp:LinkButton ID="lnkedit" runat="server" CssClass="btn btn-sm btn-outline-info"><i class="fa fa-edit"></i></asp:LinkButton>
                        <asp:LinkButton ID="btndel" runat="server" OnClientClick="return confirm('Are you sure you want to delete this product?')" CssClass="btn btn-sm btn-outline-danger"><i class="fa fa-trash"></i></asp:LinkButton>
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
    <script>
    $(document).ready(function () {
        $("#productTable").tablePaginate({
            recordsPerPage: 10,
            searchPlaceholder: "Search Product..."
        });
    });
    </script>
</asp:Content>
