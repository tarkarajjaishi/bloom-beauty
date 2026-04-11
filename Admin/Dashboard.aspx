<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="BloomBeauty.Admin.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="text-purple"><i class="fa fa-dashboard"></i> Admin Dashboard</h3>
        <span class="text-muted">Welcome, <strong><%= User.Identity.Name %></strong></span>
    </div>

    <!-- Stats Cards Row -->
    <div class="row mb-4">
        <div class="col-md-2">
            <div class="card text-white bg-primary mb-3">
                <div class="card-body text-center p-3">
                    <i class="fa fa-users fa-2x mb-2"></i>
                    <h4 class="mb-0"><asp:Literal ID="litTotalUsers" runat="server" /></h4>
                    <small>Total Users</small>
                </div>
            </div>
        </div>
        <div class="col-md-2">
            <div class="card text-white bg-success mb-3">
                <div class="card-body text-center p-3">
                    <i class="fa fa-shopping-bag fa-2x mb-2"></i>
                    <h4 class="mb-0"><asp:Literal ID="litTotalProducts" runat="server" /></h4>
                    <small>Total Products</small>
                </div>
            </div>
        </div>
        <div class="col-md-2">
            <div class="card text-white bg-info mb-3">
                <div class="card-body text-center p-3">
                    <i class="fa fa-th-large fa-2x mb-2"></i>
                    <h4 class="mb-0"><asp:Literal ID="litTotalCategories" runat="server" /></h4>
                    <small>Total Categories</small>
                </div>
            </div>
        </div>
        <div class="col-md-2">
            <div class="card text-white bg-secondary mb-3">
                <div class="card-body text-center p-3">
                    <i class="fa fa-list-alt fa-2x mb-2"></i>
                    <h4 class="mb-0"><asp:Literal ID="litTotalOrders" runat="server" /></h4>
                    <small>Total Orders</small>
                </div>
            </div>
        </div>
        <div class="col-md-2">
            <div class="card text-white bg-warning mb-3">
                <div class="card-body text-center p-3">
                    <i class="fa fa-clock-o fa-2x mb-2"></i>
                    <h4 class="mb-0"><asp:Literal ID="litPendingOrders" runat="server" /></h4>
                    <small>Pending Orders</small>
                </div>
            </div>
        </div>
        <div class="col-md-2">
            <div class="card text-white bg-danger mb-3">
                <div class="card-body text-center p-3">
                    <i class="fa fa-money fa-2x mb-2"></i>
                    <h4 class="mb-0">Rs. <asp:Literal ID="litTotalRevenue" runat="server" /></h4>
                    <small>Total Revenue</small>
                </div>
            </div>
        </div>
    </div>

    <!-- Quick Links -->
    <div class="row mb-4">
        <div class="col-md-12">
            <div class="card">
                <div class="card-header bg-purple text-white">
                    <i class="fa fa-link"></i> Quick Links
                </div>
                <div class="card-body">
                    <a href="ManageProducts.aspx" class="btn btn-outline-success mr-2 mb-2"><i class="fa fa-shopping-bag"></i> Manage Products</a>
                    <a href="AddProduct.aspx" class="btn btn-outline-success mr-2 mb-2"><i class="fa fa-plus"></i> Add Product</a>
                    <a href="ManageCategories.aspx" class="btn btn-outline-info mr-2 mb-2"><i class="fa fa-th-large"></i> Manage Categories</a>
                    <a href="AddCategory.aspx" class="btn btn-outline-info mr-2 mb-2"><i class="fa fa-plus"></i> Add Category</a>
                    <a href="ManageOrders.aspx" class="btn btn-outline-warning mr-2 mb-2"><i class="fa fa-list-alt"></i> Manage Orders</a>
                    <a href="ManageUsers.aspx" class="btn btn-outline-primary mr-2 mb-2"><i class="fa fa-users"></i> Manage Users</a>
                </div>
            </div>
        </div>
    </div>

    <!-- Recent Orders -->
    <div class="row">
        <div class="col-md-12">
            <div class="card">
                <div class="card-header bg-purple text-white">
                    <i class="fa fa-clock-o"></i> Recent Orders
                </div>
                <div class="card-body p-0">
                    <asp:Repeater ID="rptRecentOrders" runat="server">
                        <HeaderTemplate>
                            <table class="table table-hover mb-0">
                                <thead class="thead-light">
                                    <tr>
                                        <th>Order #</th>
                                        <th>Customer</th>
                                        <th>Date</th>
                                        <th>Total</th>
                                        <th>Status</th>
                                        <th>Action</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><strong>#<%# Eval("Id") %></strong></td>
                                <td><%# Eval("FullName") %></td>
                                <td><%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %></td>
                                <td><strong>Rs. <%# Eval("TotalAmount", "{0:N2}") %></strong></td>
                                <td>
                                    <span class='badge <%# GetStatusBadgeClass(Eval("Status").ToString()) %>'>
                                        <%# Eval("Status") %>
                                    </span>
                                </td>
                                <td>
                                    <a href='ManageOrders.aspx' class="btn btn-sm btn-purple">
                                        <i class="fa fa-eye"></i> View
                                    </a>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoOrders" runat="server" Visible="false">
                        <div class="text-center py-4 text-muted">
                            <p class="mb-0">No orders found.</p>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
