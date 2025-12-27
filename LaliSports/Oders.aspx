<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true"
    CodeBehind="Oders.aspx.cs" Inherits="LaliSports.Oders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div>
                <h1>Orders</h1>
            </div>
        </div>

        <div class="row py-2 justify-content-center">

            <asp:Repeater ID="rptorder" runat="server" OnItemDataBound="rptorder_ItemDataBound">
                <ItemTemplate>

                    <div class="col-lg-10 col-sm-12 mb-3 border-bottom">

                        <!-- Order Header -->
                        <div class="bg-green1 h1-60 d-flex justify-content-between p-2">
                            <div>
                                <span>Order Date</span>&nbsp;&nbsp;&nbsp;&nbsp;<span>Order At</span><br />
                                <span><%# Eval("orderAt", "{0:dd/MM/yyyy}") %></span>&nbsp;&nbsp;&nbsp;&nbsp;
                                <span><%# Eval("Address") %></span>
                            </div>
                            <div>
                                <span>Status</span><br />
                                <span><%# Eval("Status") %></span>
                            </div>
                            <div>
                                <span style="margin-right: 20px">Order No:</span><br />
                                <span><%# Eval("OrderNo") %></span>
                            </div>
                        </div>
                        <asp:Repeater ID="rptitem" runat="server">
                            <ItemTemplate>
                                <div class="bg-lightgray p-2">
                                    <div class="d-flex justify-content-between">

                                        <div class="d-flex">
                                            <img src='/UploadImage/<%# GetFirstImage(Eval("productimg")) %>' 
                                                 width="80" height="80" style="object-fit:cover;" />

                                            <span class="ms-3 mt-3 h5"><%# Eval("Name") %></span>
                                            <asp:HiddenField ID="hdnproductid" runat="server" Value='<%# Eval("productid") %>' />
                                            <asp:HiddenField ID="hdnorderid" runat="server" Value='<%# Eval("OrderId") %>' />
                                        </div>
                                        <div class="mt-4">
                                            <asp:LinkButton ID="btnview" runat="server" 
                                                Text="View Details" CssClass="btn btn-outline-primary" Width="130" OnClick="btnview_Click"></asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
