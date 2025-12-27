<%@ Page Title="" Language="C#" MasterPageFile="~/generalMaster.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="LaliSports.Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="d-flex justify-content-between mt-3">
                <h4>Cart Items</h4>
                <span>
                    <asp:Label ID="lbladd" runat="server"></asp:Label>
                    <asp:LinkButton ID="btnOpenPopup" runat="server" CssClass="btn btn-sm btn-outline-info" OnClientClick="openPopup(); return false;">Edit</asp:LinkButton>
                </span>
            </div>
            <div class="col-lg-9 col-sm-12 p-2">

                <asp:Repeater ID="rptCart" runat="server" OnItemCommand="rptCart_ItemCommand">
                    <ItemTemplate>
                        <div class="cart-item mb-3 card p-3">
                            <div class="row g-0 align-items-center">
                                <div class="col-sm-3 text-center p-2" style="background-color: #f7f7f7;">
                                    <a href='aboutProduct?productId=<%# Eval("productId") %>'>
                                        <img src='/UploadImage/<%# GetFirstImage(Eval("productimg")) %>'
                                            class='img-fluid rounded' alt='Product Image' />
                                    </a>
                                </div>
                                <div class="col-sm-9 p-3">
                                    <h5 class="mb-1"><%# Eval("ProductName") %></h5>
                                    <p class="mb-1 text-muted">
                                        M.R.P: ₹<del><%# string.Format("{0:F2}", Eval("price")) %></del>
                                    </p>
                                    <p class="mb-1 fw-bold text-success">
                                        Discounted: ₹
                                        <asp:Label ID="lblTotal" runat="server" Visible="true"
                                            Text='<%# string.Format("{0:F2}", Convert.ToDecimal(Eval("discountedPrice")) * Convert.ToInt32(Eval("cartquantity"))) %>'
                                            CssClass="fw-bold"></asp:Label>
                                    </p>
                                    <p class="mb-1 text-danger">
                                        Save: <%# Eval("discountPercentage") %>%
                                    </p>
                                    <asp:Label ID="lbldp" runat="server" Text='<%# Eval("discountedPrice") %>' Visible="false"></asp:Label>

                                    <div class="d-flex align-items-center mt-2">
                                        <asp:Button runat="server" CssClass="btn btn-sm btn-outline-danger me-2"
                                            ID="btnDecr" Text="-" CommandName="decr" CommandArgument='<%# Eval("productId") %>' />
                                        <asp:TextBox ID="txtqty" runat="server" Text='<%# Eval("cartquantity") %>'
                                            CssClass="form-control text-center" ReadOnly="true" Style="width: 60px;"></asp:TextBox>
                                        <asp:Button runat="server" CssClass="btn btn-sm btn-outline-warning ms-2"
                                            ID="btnIncr" Text="+" CommandName="Incr" CommandArgument='<%# Eval("productId") %>' />
                                    </div>
                                    <div class="mt-2" style="text-align: end">
                                        <asp:LinkButton ID="btnDelete" runat="server" Text="Remove" CssClass="btn btn-sm btn-danger"
                                            CommandName="DLT" CommandArgument='<%# Eval("productId") %>' />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="col-lg-3 col-sm-12 p-2" id="cart" runat="server">
                <div class="card p-3 carttotalbox">
                    <span class="fw-bolder">Cart Total 
                         <span class="fw-normal">(
                         <asp:Label ID="lbltotalitem" runat="server"></asp:Label>
                             items)
                         </span>
                    </span>
                    <hr style="border: none; border-top: 2px dashed seagreen;" />
                    <div class="d-flex" style="justify-content: space-between">
                        <div>Price:</div>
                        <div>
                            <asp:Label ID="lblprice" runat="server">0.00</asp:Label>
                        </div>
                    </div>
                    <div class="d-flex" style="justify-content: space-between">
                        <div>Discount Price:</div>
                        <asp:Label ID="lbldiscount" runat="server"></asp:Label>
                    </div>
                    <hr style="border: none; border-top: 2px dashed seagreen;" />
                    <div class="d-flex" style="justify-content: space-between">
                        <div>Total Price:</div>
                        <asp:Label ID="lbltotal" runat="server" CssClass="fs-5 text-dark"></asp:Label>
                    </div>


                </div>
                <div class="mt-3">
                    <asp:LinkButton ID="btnBuy" runat="server" CssClass="btn btn-warning form-control" OnClick="btnBuy_Click" Text="Buy Now" ></asp:LinkButton>
                </div>
                <div class="card p-3 mt-3" id="paymodecontainer" runat="server">
                    <div>
                        <h6>Select Payment Mode</h6>
                    </div>
                    <div>
                        <asp:RadioButtonList ID="rdopaymode" runat="server" AutoPostBack="true" CssClass="radio-list" >
                            <asp:ListItem Text="Credit Card" Value="CreditCard" />
                            <asp:ListItem Text="Debit Card" Value="DebitCard" />
                            <asp:ListItem Text="PayPal" Value="PayPal" />
                            <asp:ListItem Text="Cash on Delivery" Value="COD" />
                        </asp:RadioButtonList>
                    </div>
                    <div class="mt-3">
                        <asp:Button ID="btnplaceorder" runat="server" OnClick="btnplaceorder_Click" CssClass="form-control btn btn-warning" Text="Place Order" />
                    </div>
                    <asp:Label ID="lblplaceorder" runat="server" ForeColor="Red"></asp:Label>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal Popup -->
    <div class="modal fade" id="addressModal" tabindex="-1" aria-labelledby="addressModalLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-success text-white">
                    <h5 class="modal-title" id="addressModalLabel">Enter Address Details</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>

                <div class="modal-body">
                    <div class="mb-3">
                        <label for="address" class="form-label">Address</label>
                        <asp:TextBox ID="address" runat="server" CssClass="form-control" />
                    </div>

                    <div class="mb-3">
                        <label for="Mobile" class="form-label">Mobile</label>
                        <asp:TextBox ID="Mobile" runat="server" CssClass="form-control" />
                    </div>

                    <div class="mb-3">
                        <label for="Pin" class="form-label">Pin Code</label>
                        <asp:TextBox ID="Pin" runat="server" CssClass="form-control" />
                    </div>

                    <div class="mb-3">
                        <label for="Landmark" class="form-label">Landmark</label>
                        <asp:TextBox ID="Landmark" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="modal-footer">
                    <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="btn btn-success" Text="Save" />
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Label ID="lblmsg" runat="server" ForeColor="Green"></asp:Label>
                </div>
            </div>
        </div>
    </div>
  <%--Empty Cart--%>
    <div class="col-sm-12 p-5" id="emptycart" runat="server">
        <div style="border:1px solid black;box-shadow:0px 5px 5px 5px gray;text-align:center">
            <h1>Your Cart is Empty</h1>
        </div>
    </div>
    <script>
        // JavaScript to open the Bootstrap modal
        function openPopup() {
            var myModal = new bootstrap.Modal(document.getElementById('addressModal'));
            myModal.show();
        }
    </script>
</asp:Content>
