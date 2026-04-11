<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="BloomBeauty.Checkout" %>

<asp:Content ID="HeadContent1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .payment-options label {
            display: block;
            padding: 12px 15px;
            margin-bottom: 8px;
            border: 2px solid #e0e0e0;
            border-radius: 8px;
            cursor: pointer;
            transition: all 0.2s;
        }
        .payment-options label:hover {
            border-color: #8B5CF6;
            background: #f8f5ff;
        }
        .payment-options input[type="radio"] {
            margin-right: 10px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h3 class="text-purple mb-4"><i class="fa fa-credit-card"></i> Checkout</h3>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false"></asp:Label>

    <asp:Panel ID="pnlCheckout" runat="server">
        <div class="row">
            <!-- Left Column: Shipping + Payment -->
            <div class="col-md-7">
                <!-- Shipping Address -->
                <div class="card shadow-sm mb-4" style="border-radius: 10px;">
                    <div class="card-header bg-purple text-white">
                        <h5 class="mb-0"><i class="fa fa-truck"></i> Shipping Address</h5>
                    </div>
                    <div class="card-body p-4">
                        <div class="form-group">
                            <label class="font-weight-bold"><i class="fa fa-map-marker"></i> Delivery Address</label>
                            <asp:TextBox ID="txtShippingAddress" runat="server" CssClass="form-control"
                                TextMode="MultiLine" Rows="3" placeholder="Enter your full shipping address"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtShippingAddress"
                                ErrorMessage="Shipping address is required." CssClass="text-danger small" Display="Dynamic"
                                ValidationGroup="Checkout" />
                        </div>
                    </div>
                </div>

                <!-- Payment Method -->
                <div class="card shadow-sm mb-4" style="border-radius: 10px;">
                    <div class="card-header bg-purple text-white">
                        <h5 class="mb-0"><i class="fa fa-money"></i> Payment Method</h5>
                    </div>
                    <div class="card-body p-4">
                        <asp:RadioButtonList ID="rblPaymentMethod" runat="server" CssClass="payment-options"
                            AutoPostBack="true" OnSelectedIndexChanged="rblPaymentMethod_SelectedIndexChanged"
                            RepeatLayout="Flow" CausesValidation="false">
                            <asp:ListItem Value="Cash on Delivery" Selected="True">Cash on Delivery</asp:ListItem>
                            <asp:ListItem Value="eSewa">eSewa Digital Wallet</asp:ListItem>
                        </asp:RadioButtonList>

                        <!-- Cash on Delivery Info -->
                        <asp:Panel ID="pnlCOD" runat="server">
                            <div class="mt-3 p-3 bg-light rounded">
                                <div class="d-flex align-items-center">
                                    <img src="Images/cod-icon.svg" alt="Cash on Delivery" style="height: 50px;" class="mr-3" />
                                    <div>
                                        <h6 class="mb-1 font-weight-bold">Cash on Delivery</h6>
                                        <p class="mb-0 text-muted small">Pay with cash when your order is delivered to your doorstep.</p>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <!-- eSewa Payment Panel -->
                        <asp:Panel ID="pnlEsewa" runat="server" Visible="false">
                            <div class="mt-3 p-3 border rounded" style="border-color: #60BB46 !important; background: #f8fff5;">
                                <div class="text-center mb-3">
                                    <img src="Images/esewa-logo.svg" alt="eSewa" style="height: 60px;" />
                                </div>
                                <p class="text-center text-muted small mb-3">
                                    Pay securely using your eSewa digital wallet. Enter your eSewa mobile number to proceed.
                                </p>
                                <div class="form-group">
                                    <label class="font-weight-bold" style="color: #60BB46;">
                                        <i class="fa fa-mobile fa-lg"></i> eSewa Mobile Number
                                    </label>
                                    <asp:TextBox ID="txtEsewaPhone" runat="server" CssClass="form-control"
                                        placeholder="e.g., 98XXXXXXXX" MaxLength="10"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label class="font-weight-bold" style="color: #60BB46;">
                                        <i class="fa fa-key"></i> eSewa Transaction PIN
                                    </label>
                                    <asp:TextBox ID="txtEsewaPin" runat="server" CssClass="form-control"
                                        TextMode="Password" placeholder="Enter your eSewa PIN" MaxLength="6"></asp:TextBox>
                                </div>
                                <div class="alert alert-info small mb-0">
                                    <i class="fa fa-info-circle"></i>
                                    <strong>Secure Payment:</strong> Amount of
                                    <strong>Rs. <asp:Literal ID="litEsewaAmount" runat="server" /></strong>
                                    will be deducted from your eSewa wallet.
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <!-- Right Column: Order Summary -->
            <div class="col-md-5">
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
                        <div class="d-flex justify-content-between align-items-center mb-2">
                            <span class="text-muted">Subtotal:</span>
                            <span>Rs. <asp:Literal ID="litSubtotal" runat="server" /></span>
                        </div>
                        <div class="d-flex justify-content-between align-items-center mb-2">
                            <span class="text-muted">Shipping:</span>
                            <span class="text-success font-weight-bold">Free</span>
                        </div>
                        <div class="d-flex justify-content-between align-items-center mb-2">
                            <span class="text-muted">Payment:</span>
                            <asp:Label ID="lblPaymentDisplay" runat="server" Text="Cash on Delivery" CssClass="font-weight-bold"></asp:Label>
                        </div>
                        <hr />
                        <div class="d-flex justify-content-between align-items-center">
                            <h5 class="mb-0 font-weight-bold">Total:</h5>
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
