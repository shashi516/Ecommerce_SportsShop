<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true" CodeBehind="Registration.aspx.cs" Inherits="LaliSports.Registration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid register">
        <div class="row">
            <div class="col-md-3 register-left">
                <img src="images/logo.png" width="200"/>
                <p>Already Have an accout?</p>
                <asp:LinkButton ID="btnLogin1" runat="server" Text="Login" CssClass="btn btn-warning" OnClick="btnLogin1_Click"></asp:LinkButton>
            </div>
            <div class="col-md-9 register-right" id="register" runat="server">
                <div class="tab-content" id="myTabContent">
                    <div class="tab-pane fade show active" id="home" role="tabpanel" aria-labelledby="home-tab">
                        <h3 class="register-heading">Register Here</h3>
                        <div class="row register-form">
                            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                            <div class="col-lg-6 col-sm-12">
                                <div class="form-group">
                                    <asp:TextBox ID="txtname" runat="server" CssClass="form-control" placeholder="Enter Name *" />
                                </div>
                                <div class="form-group">
                                    <asp:TextBox ID="txtphone" runat="server" CssClass="form-control" placeholder="Your Phone *" />
                                </div>
                                <div class="form-group">
                                    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder=" Confirm Password *" />
                                </div>
                            </div>
                            <div class="col-lg-6 col-sm-12">
                                <div class="form-group">
                                    <asp:TextBox ID="txtemail" runat="server" CssClass="form-control" placeholder="Your Email *" />
                                </div>

                                <div class="form-group">
                                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder=" Password *" />
                                </div>
                                <div class="form-group" style="text-align: center">
                                    <asp:RadioButtonList ID="rblEmpGender" runat="server" CssClass="maxl" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="Male" Value="male" Selected="True" Style="background-color: white; padding-left: 20px; padding-right: 20px" />
                                        <asp:ListItem Text="Female" Value="female" Style="background-color: white; padding-left: 20px; padding-right: 20px" />
                                    </asp:RadioButtonList>
                                </div>
                                <asp:Button ID="btnEmpRegister" runat="server" CssClass="btnRegister" Text="Register" OnClick="btnEmpRegister_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
