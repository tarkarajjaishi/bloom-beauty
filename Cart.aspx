<%@ Page Title="My Cart" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="BloomBeauty.Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h3 class="text-purple mb-4"><i class="fa fa-shopping-cart"></i> My Cart</h3>

    <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success d-block" Visible="false"></asp:Label>

    <!-- Cart Items -->
    <asp:Panel ID="pnlCart" runat="server">
        <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="false"
            CssClass="table table-bordered gridview-style" DataKeyNames="CartItemId"
            OnRowCommand="gvCart_RowCommand" GridLines="None">
            <Columns>
                <asp:TemplateField HeaderText="Product">
                    <ItemTemplate>
                        <div class="d-flex align-items-center">
                            <img src='<%# Eval("ImageUrl") %>' alt='<%# Eval("ProductName") %>'
                                 style="width: 60px; height: 60px; object-fit: cover; border-radius: 5px;"
                                 onerror="this.src='https://via.placeholder.com/60x60?text=No+Image'" class="mr-3" />
                            <span class="font-weight-bold"><%# Eval("ProductName") %></span>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Price">
                    <ItemTemplate>
                        Rs. <%# Eval("Price", "{0:N2}") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantity">
                    <ItemTemplate>
                        <div class="d-flex align-items-center">
                            <asp:LinkButton ID="btnDecrease" runat="server" CommandName="Decrease"
                                CommandArgument='<%# Eval("CartItemId") %>' CssClass="btn btn-sm btn-outline-secondary">
                                <i class="fa fa-minus"></i>
                            </asp:LinkButton>
                            <span class="mx-2 font-weight-bold"><%# Eval("Quantity") %></span>
                            <asp:LinkButton ID="btnIncrease" runat="server" CommandName="Increase"
                                CommandArgument='<%# Eval("CartItemId") %>' CssClass="btn btn-sm btn-outline-secondary">
                                <i class="fa fa-plus"></i>
                            </asp:LinkButton>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Subtotal">
                    <ItemTemplate>
                        <span class="font-weight-bold text-purple">Rs. <%# Eval("Subtotal", "{0:N2}") %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnRemove" runat="server" CommandName="RemoveItem"
                            CommandArgument='<%# Eval("CartItemId") %>' CssClass="btn btn-sm btn-danger"
                            OnClientClick="return confirm('Remove this item from cart?');">
                            <i class="fa fa-trash"></i> Remove
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div class="text-center py-4 text-muted">
                    <p>No items in your cart.</p>
                </div>
            </EmptyDataTemplate>
        </asp:GridView>

        <!-- Cart Total & Actions -->
        <asp:Panel ID="pnlCartActions" runat="server">
            <div class="row mt-4">
                <div class="col-md-6">
                    <a href="Products.aspx" class="btn btn-outline-purple">
                        <i class="fa fa-arrow-left"></i> Continue Shopping
                    </a>
                </div>
                <div class="col-md-6 text-right">
                    <div class="card shadow-sm" style="border-radius: 10px;">
                        <div class="card-body">
                            <h5>Cart Total</h5>
                            <h3 class="text-purple font-weight-bold">Rs. <asp:Literal ID="litTotal" runat="server" /></h3>
                            <asp:Button ID="btnCheckout" runat="server" Text="Proceed to Checkout"
                                CssClass="btn btn-purple btn-lg btn-block mt-3" OnClick="btnCheckout_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </asp:Panel>

    <!-- Empty Cart -->
    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <div class="text-center py-5">
            <i class="fa fa-shopping-cart fa-3x text-muted mb-3"></i>
            <h4 class="text-muted">Your cart is empty</h4>
            <p class="text-muted">Looks like you haven't added any products yet.</p>
            <a href="Products.aspx" class="btn btn-purple"><i class="fa fa-shopping-bag"></i> Start Shopping</a>
        </div>
    </asp:Panel>

</asp:Content>
