<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LaliSports.AdminMaster.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-3 col-md-6 col-sm-12 mt-5 d-flex">
                <div class="card">
                    <div class="childcard">
                        <i class="fa fa-user icon"></i>
                    </div>
                    <div class="childcard1">
                        <span>Total Users</span>
                        <p style="font-size: 25px">
                            <asp:Label ID="lblusercount" CssClass="counter" runat="server"></asp:Label>

                        </p>
                        <br />
                    </div>
                </div>
            </div>
            <div class="col-lg-3 col-md-6 col-sm-12 mt-5 d-flex">
                <div class="card">
                    <div class="childcard">
                        <i class="fa fa-th-list icon"></i>
                    </div>
                    <div class="childcard1">
                        <span>Total Orders</span>
                        <p style="font-size: 25px">
                            <asp:Label ID="lblattempt" CssClass="counter" runat="server"></asp:Label>
                        </p>
                        <br />
                    </div>
                </div>
            </div>
            <div class="col-lg-3 col-md-6 col-sm-12 mt-5 d-flex">
                <div class="card">
                    <div class="childcard">
                        <i class="fa fa-folder-open icon"></i>
                    </div>
                    <div class="childcard1">
                        <span>Total Products</span>
                        <p style="font-size: 25px">
                            <asp:Label ID="lblexam" runat="server" CssClass="counter"></asp:Label>
                        </p>
                        <br />
                    </div>
                </div>
            </div>
            <div class="col-lg-3 col-md-6 col-sm-12 mt-5 d-flex">
                <div class="card">
                    <div class="childcard">
                        <i class="fa fa-comments icon"></i>
                    </div>
                    <div class="childcard1">
                        <span>Messages</span>
                        <p style="font-size: 25px">
                            <asp:Label ID="lblss" runat="server" CssClass="counter"></asp:Label>
                        </p>
                        <br />

                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const counters = document.querySelectorAll(".counter");
            const speed = 40;

            counters.forEach(counter => {
                const target = +counter.innerText;
                const increment = target / speed;

                let current = 0;

                function updateCount() {
                    if (current < target) {
                        current += increment;
                        counter.innerText = Math.ceil(current);
                        requestAnimationFrame(updateCount);
                    } else {
                        counter.innerText = target;
                    }
                }

                updateCount();
            });
        });
    </script>
</asp:Content>
