<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true" CodeBehind="productDiscription.aspx.cs" Inherits="LaliSports.productDiscription" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12" id="items" runat="server">
                <div class="row">
                    <div class="col-lg-6">
                        <div class="text-center mt-5 main-img justify-content-center">
                            <div id="carouselExampleIndicators" class="carousel slide" style="width: 90%; margin-left: 28px">
                                <div class="carousel-inner" id="carouselImages" runat="server">
                                </div>
                                <button class="carousel-control-prev" type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide="prev" style="color: green">
                                    <span class="carousel-control-prev-icon" aria-hidden="true" style="background-color: seagreen"></span>
                                    <span class="visually-hidden">Previous</span>
                                </button>
                                <button class="carousel-control-next" type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide="next">
                                    <span class="carousel-control-next-icon" aria-hidden="true" style="background-color: seagreen"></span>
                                    <span class="visually-hidden">Next</span>
                                </button>
                            </div>
                        </div>
                        <div class="imgs d-flex mt-4" id="thumbnailContainer" runat="server">
                        </div>
                    </div>

                    <div class="col-lg-6 mt-5 prodiscription">
                        <div>
                            <h1>
                                <asp:Label ID="lblname" runat="server"></asp:Label>
                            </h1>
                            <p class="mt-5 text-p">
                                ₹<asp:Label ID="lblsellprice" runat="server"></asp:Label>
                                &nbsp;<span class="text-normal">M.R.P</span>
                                <span class="text-p-gray">
                                    <asp:Label ID="lblmrp" runat="server"></asp:Label></span>

                            </p>
                            <span class="text-percent text-p">
                                <asp:Label ID="lblpercentage" runat="server"></asp:Label>%  Off</span>
                            <p style="margin-top: -10px">Inclusive of all Taxes</p>
                            <p>
                                <asp:Label ID="lbldiscription" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div>
                            <div class="btn--cart-wrapper">
                                <asp:Button ID="btnaddcart" runat="server" Text="Cart" CssClass="btn--cart" OnClick="btnaddcart_Click" />

                            </div>
                            <div>
                                <asp:Label ID="lblmsg" runat="server"></asp:Label>
                            </div>
                            <%-- <div class="btn--cart-wrapper">
                                <asp:Button ID="btnbuy" runat="server" Text="Buy Now" CssClass="btn--cart" />
                            </div>--%>
                        </div>

                        <div class="d-flex">
                            <asp:Button ID="btndetails" runat="server" Text="Details" CssClass="btn1" OnClick="btndetails_Click" />
                            <asp:Button ID="btnspecification" runat="server" Text="Specification" CssClass="btn1" OnClick="btnspecification_Click" />
                            <asp:Button ID="btnReview" runat="server" Text="Reviews" CssClass="btn1" />
                        </div>
                        <div class="px-2 py-4 bg-light">
                            <asp:Literal ID="Details" runat="server" Mode="PassThrough"></asp:Literal>
                            <asp:Literal ID="ltreview" runat="server" Mode="PassThrough"></asp:Literal>
                            <asp:Literal ID="lblspecification" runat="server" Mode="PassThrough"></asp:Literal>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <h3 class="mt-4">Related Products</h3>
                    <div id="relatedProducts" runat="server" class="row"></div>
                </div>
            </div>
        </div>
    </div>
    <script>
        const buttons = document.querySelectorAll('.btn1');

        buttons.forEach(button => {
            button.addEventListener('click', () => {
                buttons.forEach(btn => btn.classList.remove('active'));
                button.classList.add('active');
            });
        });
    </script>
</asp:Content>
