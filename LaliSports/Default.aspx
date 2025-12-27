<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LaliSports.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row" id="crousel">
            <div class="col-lg-12 mt-3 mb-2">
                <div id="carouselExample" class="carousel slide" data-bs-ride="carousel">
                    <div class="carousel-inner">
                        <div class="carousel-item active" data-bs-interval="5000">
                            <img src="images/cr1.jpg" class="d-block w-100 rounded" height="550" alt="">
                        </div>
                        <div class="carousel-item" data-bs-interval="5000">
                            <img src="images/cr5.jpg" class="d-block w-100 rounded" height="550" alt="...">
                        </div>
                        <div class="carousel-item">
                            <img src="images/cr7.jpg" class="d-block w-100 rounded" height="550" alt="...">
                        </div>
                        <div class="carousel-item">
                            <img src="images/cr9.jpg" class="d-block w-100 rounded" height="550" alt="...">
                        </div>
                        <div class="carousel-item">
                            <img src="images/cr2.jpg" class="d-block w-100 rounded" height="550" alt="...">
                        </div>
                        <div class="carousel-item">
                            <img src="images/cr3.jpg" class="d-block w-100 rounded" height="550" alt="...">
                        </div>
                    </div>
                    <button class="carousel-control-prev" type="button" data-bs-target="#carouselExample" data-bs-slide="prev">
                        <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                        <span class="visually-hidden">Previous</span>
                    </button>
                    <button class="carousel-control-next" type="button" data-bs-target="#carouselExample" data-bs-slide="next">
                        <span class="carousel-control-next-icon" aria-hidden="true"></span>
                        <span class="visually-hidden">Next</span>
                    </button>
                </div>
            </div>
        </div>
        <div class="row" id="collection">
            <div style="text-align: center">
                <h1>Collections</h1>
                <asp:Label ID="lblmsg" runat="server"></asp:Label>
            </div>
        </div>
        <div class="row bg-light" id="racket">
            <div class="col-lg-12 px-4">
                <div class="d-flex justify-content-between">
                    <h4>
                        <asp:Label ID="lblcollectionName" runat="server">RACKET SPORTS</asp:Label></h4>
                    <asp:LinkButton ID="lnkracket" OnClick="lnkracket_Click" runat="server">more</asp:LinkButton>
                </div>
                <div class="row wow animate__animated animate__fadeInUp" id="colrow" runat="server">
                </div>
            </div>

        </div>
        <div class="row bg-light" id="team">
            <div class="col-lg-12 px-4">
                <div class="d-flex justify-content-between">
                    <h4>TEAM SPORTS</h4>
                    <asp:LinkButton ID="lnkteamsports" runat="server" OnClick="lnkteamsports_Click">more</asp:LinkButton>
                </div>
                <div class="row wow animate__animated animate__fadeInUp" id="teamsports" runat="server">
                </div>
            </div>
        </div>
        <div class="row bg-light" id="clothe">
            <div class="col-lg-12 px-4">
                <div class="d-flex justify-content-between">
                    <h4>CLOTHES SPORTS</h4>
                    <asp:LinkButton ID="lnkclothes" runat="server" OnClick="lnkclothes_Click">more</asp:LinkButton>
                </div>
                <div class="row wow animate__animated animate__fadeInUp" id="clothesports" runat="server">
                </div>
            </div>
        </div>
        <div class="row bg-light" id="shoes">
            <div class="col-lg-12 px-4">
                <div class="d-flex justify-content-between">
                    <h4>SHOES SPORTS</h4>
                    <asp:LinkButton ID="lnkshoes" runat="server" OnClick="lnkshoes_Click">more</asp:LinkButton>
                </div>
                <div class="row wow animate__animated animate__fadeInUp" id="shoesports" runat="server">
                </div>
            </div>
        </div>
    </div>
    <script>
        new WOW().init();
    </script>
</asp:Content>
