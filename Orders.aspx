<%@ Page Title="My Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="BloomBeauty.Orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h3 class="text-purple mb-4"><i class="fa fa-list-alt"></i> My Orders</h3>

    <!-- Orders Grid -->
    <asp:Panel ID="pnlOrders" runat="server">
        <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="false"
            CssClass="table table-hover gridview-style" GridLines="None">
            <Columns>
                <asp:TemplateField HeaderText="Order #">
                    <ItemTemplate>
                        <span class="font-weight-bold">#<%# Eval("Id") %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date">
                    <ItemTemplate>
                        <%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total">
                    <ItemTemplate>
                        <span class="font-weight-bold">Rs. <%# Eval("TotalAmount", "{0:N2}") %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <span class='badge <%# GetStatusBadgeClass(Eval("Status").ToString()) %>'>
                            <%# Eval("Status") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Payment">
                    <ItemTemplate>
                        <%# Eval("PaymentMethod") %>
                        <br />
                        <small class='<%# Eval("PaymentStatus").ToString() == "Paid" ? "text-success" : "text-warning" %>'>
                            <%# Eval("PaymentStatus") %>
                        </small>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Items">
                    <ItemTemplate>
                        <%# Eval("ItemCount") %> item(s)
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <a href='OrderDetails.aspx?id=<%# Eval("Id") %>' class="btn btn-sm btn-purple">
                            <i class="fa fa-eye"></i> View Details
                        </a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div class="text-center py-4 text-muted">
                    <p>No orders found.</p>
                </div>
            </EmptyDataTemplate>
        </asp:GridView>
    </asp:Panel>

    <!-- No Orders -->
    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <div class="text-center py-5">
            <i class="fa fa-list-alt fa-3x text-muted mb-3"></i>
            <h4 class="text-muted">No orders yet</h4>
            <p class="text-muted">You haven't placed any orders. Start shopping to place your first order!</p>
            <a href="Products.aspx" class="btn btn-purple"><i class="fa fa-shopping-bag"></i> Start Shopping</a>
        </div>
    </asp:Panel>

</asp:Content>
