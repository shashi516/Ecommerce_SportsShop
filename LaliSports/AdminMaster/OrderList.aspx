<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster/AdminMaster.Master" AutoEventWireup="true" CodeBehind="OrderList.aspx.cs" Inherits="LaliSports.AdminMaster.OrderList" %>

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
                                    <th>Order No.</th>
                                    <th>Quantity</th>
                                    <th>Payable Amount</th>
                                    <th>Payment Mode</th>
                                    <th>Address</th>
                                    <th>Payment Status</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>

                    <ItemTemplate>
                        <tr style="text-align: center">
                            <td><%# Container.ItemIndex+1 %></td>

                            <td style="color:navy">
                                <%# Eval("orderNo") %>
                                <asp:Label ID="lblbind" runat="server" Text='<%# Eval("orderNo") %>' Visible="false"></asp:Label>
                                <asp:Label ID="lblrgno" runat="server" Text='<%# Eval("regno") %>' Visible="false"></asp:Label>
                            </td>
                            <td>
                                <%# Eval("quantity") %>

                            </td>
                            <td><%# string.Format("{0:f2}", Eval("Finalamount")) %></td>
                            <td><%#  Eval("paymentMethod") %></td>
                            <td><%#  Eval("Address") %></td>
                            <td style='<%# "color:" + Eval("color") %>'>
                                <%# Eval("PaymentStatus") %>
                            </td>
                            <td class="d-flex gap-1">
                                <asp:LinkButton ID="lnkedit" runat="server" OnClick="lnkedit_Click" CssClass="btn btn-sm btn-outline-info">View all</asp:LinkButton>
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
