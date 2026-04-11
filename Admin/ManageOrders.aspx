<%@ Page Title="Manage Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageOrders.aspx.cs" Inherits="BloomBeauty.Admin.ManageOrders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="text-purple"><i class="fa fa-list-alt"></i> Manage Orders</h3>
        <a href="Dashboard.aspx" class="btn btn-outline-secondary"><i class="fa fa-arrow-left"></i> Back to Dashboard</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert alert-info d-block" />

    <!-- Status Filter -->
    <div class="card mb-4">
        <div class="card-body">
            <div class="form-inline">
                <label class="mr-2"><i class="fa fa-filter"></i> Filter by Status:</label>
                <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-control mr-2" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                    <asp:ListItem Value="All" Text="All Orders" />
                    <asp:ListItem Value="Pending" Text="Pending" />
                    <asp:ListItem Value="Confirmed" Text="Confirmed" />
                    <asp:ListItem Value="Shipped" Text="Shipped" />
                    <asp:ListItem Value="Delivered" Text="Delivered" />
                    <asp:ListItem Value="Cancelled" Text="Cancelled" />
                </asp:DropDownList>
                <asp:Label ID="lblOrderCount" runat="server" CssClass="text-muted" />
            </div>
        </div>
    </div>

    <!-- Orders Grid -->
    <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="false"
        CssClass="table table-bordered gridview-style" GridLines="None"
        DataKeyNames="Id"
        OnRowCommand="gvOrders_RowCommand">
        <Columns>
            <asp:TemplateField HeaderText="Order #">
                <ItemTemplate>
                    <strong>#<%# Eval("Id") %></strong>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Customer">
                <ItemTemplate>
                    <%# Eval("FullName") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Date">
                <ItemTemplate>
                    <%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Total (Rs.)">
                <ItemTemplate>
                    <strong>Rs. <%# Eval("TotalAmount", "{0:N2}") %></strong>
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
                    <small class='<%# Eval("PaymentStatus").ToString() == "Paid" ? "text-success font-weight-bold" : "text-warning" %>'>
                        <%# Eval("PaymentStatus") %>
                    </small>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Items">
                <ItemTemplate>
                    <%# Eval("ItemCount") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Update Status">
                <ItemTemplate>
                    <div class="form-inline">
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm mr-1">
                            <asp:ListItem Value="Pending" Text="Pending" />
                            <asp:ListItem Value="Confirmed" Text="Confirmed" />
                            <asp:ListItem Value="Shipped" Text="Shipped" />
                            <asp:ListItem Value="Delivered" Text="Delivered" />
                            <asp:ListItem Value="Cancelled" Text="Cancelled" />
                        </asp:DropDownList>
                        <asp:Button ID="btnUpdateStatus" runat="server" Text="Update" CssClass="btn btn-sm btn-info"
                            CommandName="UpdateStatus" CommandArgument='<%# Eval("Id") %>' />
                    </div>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="View">
                <ItemTemplate>
                    <a href='<%# ResolveUrl("~/OrderDetails.aspx?id=" + Eval("Id")) %>' class="btn btn-sm btn-purple">
                        <i class="fa fa-eye"></i>
                    </a>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <div class="text-center py-4 text-muted">
                <i class="fa fa-list-alt fa-2x mb-2"></i>
                <p>No orders found.</p>
            </div>
        </EmptyDataTemplate>
    </asp:GridView>

</asp:Content>
