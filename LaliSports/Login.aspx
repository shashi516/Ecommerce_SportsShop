<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LaliSports.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid register">
    <div class="row">
        <div class="col-sm-5 register-left">
            <img src="images/logo.png" width="100" />
            <p>if you don't have any account</p>
            <asp:LinkButton ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-warning" OnClick="btnRegister_Click"></asp:LinkButton>
        </div>
        <div class="col-sm-7 register-right" id="login" runat="server">
            <div class="tab-content">
                <div class="tab-pane fade show active" role="tabpanel" aria-labelledby="home-tab">
                    <h3 class="register-heading">Login Here </h3>
                    <div class="row register-form">
                        <asp:Label ID="lbllogmsg" runat="server"></asp:Label>
                        <div class="col-sm-12">
                            <div class="form-group">
                                <asp:TextBox ID="txtemaillog" runat="server" CssClass="form-control" placeholder="Your Email *" />
                            </div>
                            <div class="form-group">
                                <asp:TextBox ID="txtpasslog" runat="server" CssClass="form-control" placeholder="Your Password *" />
                            </div>
                            <asp:Button ID="btnLogIn" runat="server" CssClass="btnRegister" Text="Login" OnClick="btnLogIn_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
</asp:Content>
