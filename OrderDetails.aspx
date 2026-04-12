<%@ Page Title="Order Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderDetails.aspx.cs" Inherits="BloomBeauty.OrderDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Success Message -->
    <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
        <div class="alert alert-success">
            <i class="fa fa-check-circle"></i> Your order has been placed successfully!
        </div>
    </asp:Panel>

    <!-- Order Details -->
    <asp:Panel ID="pnlOrder" runat="server">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <h3 class="text-purple mb-0">
                <i class="fa fa-file-text-o"></i> Order #<asp:Literal ID="litOrderId" runat="server" />
            </h3>
            <a href="Orders.aspx" class="btn btn-outline-purple">
                <i class="fa fa-arrow-left"></i> Back to Orders
            </a>
        </div>

        <div class="row">
            <!-- Order Info -->
            <div class="col-md-8">
                <div class="card shadow-sm mb-4" style="border-radius: 10px;">
                    <div class="card-header bg-purple text-white">
                        <h5 class="mb-0"><i class="fa fa-info-circle"></i> Order Information</h5>
                    </div>
                    <div class="card-body p-4">
                        <div class="row mb-3">
                            <div class="col-sm-4 font-weight-bold">Order Number:</div>
                            <div class="col-sm-8">#<asp:Literal ID="litOrderNum" runat="server" /></div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-sm-4 font-weight-bold">Order Date:</div>
                            <div class="col-sm-8"><asp:Literal ID="litOrderDate" runat="server" /></div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-sm-4 font-weight-bold">Status:</div>
                            <div class="col-sm-8"><asp:Literal ID="litStatus" runat="server" /></div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-sm-4 font-weight-bold">Payment Method:</div>
                            <div class="col-sm-8">
                                <asp:Literal ID="litPaymentMethod" runat="server" />
                                <asp:Literal ID="litPaymentStatus" runat="server" />
                            </div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-sm-4 font-weight-bold">Shipping Address:</div>
                            <div class="col-sm-8"><asp:Literal ID="litAddress" runat="server" /></div>
                        </div>
                    </div>
                </div>

                <!-- Order Items -->
                <div class="card shadow-sm mb-4" style="border-radius: 10px;">
                    <div class="card-header bg-purple text-white">
                        <h5 class="mb-0"><i class="fa fa-shopping-bag"></i> Order Items</h5>
                    </div>
                    <div class="card-body p-4">
                        <asp:Repeater ID="rptItems" runat="server">
                            <HeaderTemplate>
                                <table class="table table-bordered">
                                    <thead>
                                        <tr class="bg-light">
                                            <th>Product</th>
                                            <th class="text-right">Price</th>
                                            <th class="text-center">Quantity</th>
                                            <th class="text-right">Subtotal</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("ProductName") %></td>
                                            <td class="text-right">Rs. <%# Eval("Price", "{0:N2}") %></td>
                                            <td class="text-center"><%# Eval("Quantity") %></td>
                                            <td class="text-right font-weight-bold">Rs. <%# Eval("Subtotal", "{0:N2}") %></td>
                                        </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                    </tbody>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>

                        <div class="text-right mt-3">
                            <h4 class="text-purple font-weight-bold">Total: Rs. <asp:Literal ID="litTotal" runat="server" /></h4>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Delivery Timeline -->
            <div class="col-md-4">
                <div class="card shadow-sm mb-4" style="border-radius: 10px;">
                    <div class="card-header bg-purple text-white">
                        <h5 class="mb-0"><i class="fa fa-clock-o"></i> Delivery Timeline</h5>
                    </div>
                    <div class="card-body p-4">
                        <asp:Panel ID="pnlCancel" runat="server" Visible="false">
                            <div class="text-center py-3">
                                <i class="fa fa-times-circle fa-3x text-danger mb-2"></i>
                                <h5 class="text-danger">Order Cancelled</h5>
                                <p class="text-muted small">This order has been cancelled.</p>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlTimeline" runat="server">
                            <ul class="timeline">
                                <li id="timelinePending" runat="server" class="timeline-item">
                                    <h6 class="font-weight-bold">Order Placed</h6>
                                    <p class="text-muted small mb-0">Your order has been received</p>
                                </li>
                                <li id="timelineConfirmed" runat="server" class="timeline-item">
                                    <h6 class="font-weight-bold">Confirmed</h6>
                                    <p class="text-muted small mb-0">Order has been confirmed</p>
                                </li>
                                <li id="timelineDelivery" runat="server" class="timeline-item">
                                    <h6 class="font-weight-bold">Delivery</h6>
                                    <p class="text-muted small mb-0">Order is out for delivery</p>
                                </li>
                                <li id="timelineDelivered" runat="server" class="timeline-item">
                                    <h6 class="font-weight-bold">Delivered</h6>
                                    <p class="text-muted small mb-0">Order has been delivered</p>
                                </li>
                            </ul>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>

    </asp:Panel>

    <!-- Order Not Found -->
    <asp:Panel ID="pnlNotFound" runat="server" Visible="false">
        <div class="text-center py-5">
            <i class="fa fa-exclamation-circle fa-3x text-danger mb-3"></i>
            <h3>Order Not Found</h3>
            <p class="text-muted">The order you are looking for does not exist or you don't have permission to view it.</p>
            <a href="Orders.aspx" class="btn btn-purple"><i class="fa fa-arrow-left"></i> Back to Orders</a>
        </div>
    </asp:Panel>

</asp:Content>
