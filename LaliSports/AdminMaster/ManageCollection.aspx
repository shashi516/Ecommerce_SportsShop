<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster/AdminMaster.Master" AutoEventWireup="true" CodeBehind="ManageCollection.aspx.cs" Inherits="LaliSports.AdminMaster.ManageCollection" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
      .addcollection{
          border:2px solid black;
          width:173px;
          padding:7px;
      }
      .addcollection a{
          text-decoration:none;
      }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row row-body">
            <div class="addcollection">
                <asp:LinkButton ID="btnOpenPopup" runat="server" OnClientClick="openPopup(); return false;">
                <img src="../images/add.png" height="100" /><br />
                Add New Collection
                </asp:LinkButton>
            </div>
        </div>
        <div class="row row-body">
            <div class="table-responsive">
                <asp:Repeater ID="repeater" runat="server">
                    <HeaderTemplate>
                        <table id="example" border="1" class="table table-striped table-bordered">
                            <thead>
                                <tr>
                                    <th>Sr.No</th>
                                    <th>Collection Id</th>
                                    <th>Collection Name</th>
                                    <th>Quantity</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>

                    <ItemTemplate>
                        <tr>
                            <td><%# Container.ItemIndex+1 %></td>

                            <td>
                                <asp:Label ID="lblbind" runat="server" Text='<%# Eval("collectionId") %>' ></asp:Label>
                            </td>
                            <td>
                                <%#Eval("CollectionName") %>

                            </td>
                            <td>
                                <%#Eval("TotalProduct") %>

                            </td>
                            <td class="d-flex gap-1">
                                <asp:LinkButton ID="lnkedit" runat="server" CssClass="btn btn-sm btn-outline-info"><i class="fa fa-edit"></i></asp:LinkButton>
                                <asp:LinkButton ID="btndel" runat="server" OnClick="btndel_Click" OnClientClick="return confirm('Are you sure you want to delete this product?')" CssClass="btn btn-sm btn-outline-danger"><i class="fa fa-trash"></i></asp:LinkButton>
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
     <div class="modal fade" id="addressModal" tabindex="-1" aria-labelledby="addressModalLabel" aria-hidden="true">
     <div class="modal-dialog">
         <div class="modal-content">
             <div class="modal-header bg-success text-white">
                 <h5 class="modal-title" id="addressModalLabel">Enter Collection Details</h5>
                 <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
             </div>

             <div class="modal-body">
                 <div class="mb-3">
                     <label for="address" class="form-label">Collection Name</label>
                     <asp:TextBox ID="txtcollection" runat="server" CssClass="form-control" />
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
    <script>
        $(document).ready(function () {
            $("#productTable").tablePaginate({
                recordsPerPage: 10,
                searchPlaceholder: "Search Product..."
            });
        });
    </script>
     <script>
         // JavaScript to open the Bootstrap modal
         function openPopup() {
             var myModal = new bootstrap.Modal(document.getElementById('addressModal'));
             myModal.show();
         }
     </script>
</asp:Content>
