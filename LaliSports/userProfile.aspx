<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true" CodeBehind="userProfile.aspx.cs" Inherits="LaliSports.userProfile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="container-fluid register">
     <div class="row">
         <div class="col-lg-2 col-sm-12"></div>
         <div class="col-lg-8 col-sm-12 p-4 bg-light mt-4 rounded" style="box-shadow:0px 1px 1px 1px lightgray">
             <div style="text-align: center;">
                 <i class="fa fa-user" style="font-size: 50px; border-radius: 50%; padding: 2%; background: gray;"></i>
             </div>
         </div>
         <div class="col-lg-2 col-sm-12"></div>
     </div>
     <div class="row">
         <div class="col-lg-2 col-sm-12"></div>
         <div class="col-lg-8 p-4 bg-light mt-4 rounded" style="box-shadow:0px 1px 1px 1px lightgray">
             <asp:Label ID="lblmsg" runat="server" ForeColor="red"></asp:Label>
             <div class="row">
                 <div class="col-lg-6 col-md-6 col-sm-12 form-group">
                     <strong>Name</strong>
                     <asp:TextBox ID="txtname" runat="server" CssClass="form-control"></asp:TextBox>
                 </div>
                 <div class="col-lg-6 col-md-6 col-sm-12 form-group">
                     <strong>Email</strong>
                     <asp:TextBox ID="txtemail" runat="server" CssClass="form-control"></asp:TextBox>
                 </div>
             </div>
             <div class="row">
                 <div class="col-lg-6 col-md-6 col-sm-12 form-group">
                     <strong>Phone</strong>
                     <asp:TextBox ID="txtphone" runat="server" CssClass="form-control" ></asp:TextBox>
                 </div>
                 <div class="col-lg-6 col-md-6 col-sm-12 form-group">
                     <strong>Gender</strong>
                     <asp:TextBox ID="txtgender" runat="server" CssClass="form-control"></asp:TextBox>
                 </div>
             </div>
             <div class="row mb-3">
                 <div class="col-lg-6 col-md-6 col-sm-12 form-group">
                     <strong>Address</strong>
                     <asp:TextBox ID="txtadd" runat="server" CssClass="form-control"></asp:TextBox>
                 </div>
                 <div class="col-lg-6 col-md-6 col-sm-12 form-group">
                     <strong>Password</strong>
                     <asp:TextBox ID="txtpass" runat="server" CssClass="form-control"></asp:TextBox>
                 </div>
             </div>
             <div>
                 <asp:Button ID="btnupdate" runat="server" CssClass="btn btn-primary btn-md" Text="Update" />
             </div>
         </div>
         <div class="col-lg-2 col-sm-12"></div>
     </div>
 </div>
</asp:Content>
