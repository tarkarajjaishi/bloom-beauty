<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="BloomBeauty.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h3 class="text-purple mb-4"><i class="fa fa-credit-card"></i> Checkout</h3>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false"></asp:Label>

    <asp:Panel ID="pnlCheckout" runat="server">
        <div class="row">
            <!-- Shipping Address -->
            <div class="col-md-6">
                <div class="card shadow-sm mb-4" style="border-radius: 10px;">
                    <div class="card-header bg-purple text-white">
                        <h5 class="mb-0"><i class="fa fa-truck"></i> Shipping Address</h5>
                    </div>
                    <div class="card-body p-4">
                        <div class="form-group">
                            <label class="font-weight-bold"><i class="fa fa-map-marker"></i> Delivery Address</label>
                            <asp:TextBox ID="txtShippingAddress" runat="server" CssClass="form-control"
                                TextMode="MultiLine" Rows="4" placeholder="Enter your full shipping address"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtShippingAddress"
                                ErrorMessage="Shipping address is required." CssClass="text-danger small" Display="Dynamic"
                                ValidationGroup="Checkout" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Order Summary -->
            <div class="col-md-6">
                <div class="card shadow-sm mb-4" style="border-radius: 10px;">
                    <div class="card-header bg-purple text-white">
                        <h5 class="mb-0"><i class="fa fa-list"></i> Order Summary</h5>
                    </div>
                    <div class="card-body p-4">
                        <asp:Repeater ID="rptItems" runat="server">
                            <HeaderTemplate>
                                <table class="table table-sm">
                                    <thead>
                                        <tr>
                                            <th>Product</th>
                                            <th class="text-center">Qty</th>
                                            <th class="text-right">Subtotal</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("ProductName") %></td>
                                            <td class="text-center"><%# Eval("Quantity") %></td>
                                            <td class="text-right">Rs. <%# Eval("Subtotal", "{0:N2}") %></td>
                                        </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                    </tbody>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>

                        <hr />
                        <div class="d-flex justify-content-between align-items-center">
                            <h5 class="mb-0">Total:</h5>
                            <h4 class="text-purple font-weight-bold mb-0">Rs. <asp:Literal ID="litTotal" runat="server" /></h4>
                        </div>

                        <asp:Button ID="btnPlaceOrder" runat="server" Text="Place Order"
                            CssClass="btn btn-purple btn-lg btn-block mt-4" OnClick="btnPlaceOrder_Click"
                            ValidationGroup="Checkout" />

                        <a href="Cart.aspx" class="btn btn-outline-purple btn-block mt-2">
                            <i class="fa fa-arrow-left"></i> Back to Cart
                        </a>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <!-- Empty Cart -->
    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <div class="text-center py-5">
            <i class="fa fa-shopping-cart fa-3x text-muted mb-3"></i>
            <h4 class="text-muted">Your cart is empty</h4>
            <p class="text-muted">Add some products before checking out.</p>
            <a href="Products.aspx" class="btn btn-purple"><i class="fa fa-shopping-bag"></i> Start Shopping</a>
        </div>
    </asp:Panel>

</asp:Content>
