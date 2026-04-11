<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BloomBeauty.Default" %>
<%@ Register Src="~/Controls/HeaderBanner.ascx" TagPrefix="uc" TagName="HeaderBanner" %>
<%@ Register Src="~/Controls/FooterInfo.ascx" TagPrefix="uc" TagName="FooterInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header Banner -->
    <uc:HeaderBanner runat="server" ID="ucHeaderBanner" Title="Welcome to Bloom Beauty" Subtitle="Your one-stop shop for premium beauty products" />

    <!-- Featured Categories Section -->
    <div class="mt-4">
        <h2 class="text-center mb-4"><i class="fa fa-th-large text-purple"></i> Featured Categories</h2>

        <div class="row">
        <asp:Repeater ID="dlCategories" runat="server">
            <ItemTemplate>
                <div class="col-md-4 mb-4">
                    <div class="card h-100 shadow-sm category-card">
                        <img src='<%# Eval("ImageUrl") %>' class="card-img-top" alt='<%# Eval("Name") %>'
                             style="height: 200px; object-fit: cover;"
                             onerror="this.src='https://via.placeholder.com/400x200?text=No+Image'" />
                        <div class="card-body d-flex flex-column">
                            <h5 class="card-title text-purple"><%# Eval("Name") %></h5>
                            <p class="text-muted small"><%# Eval("Description") %></p>
                            <div class="mt-auto">
                                <a href='Products.aspx?cat=<%# Eval("Id") %>' class="btn btn-outline-purple btn-sm btn-block">
                                    <i class="fa fa-arrow-right"></i> Browse Products
                                </a>
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        </div>
    </div>

    <!-- Quick Links Section -->
    <div class="mt-5 mb-4">
        <h2 class="text-center mb-4"><i class="fa fa-link text-purple"></i> Quick Links</h2>
        <div class="row text-center">
            <div class="col-md mb-2">
                <a href="Products.aspx" class="btn btn-purple btn-lg btn-block">
                    <i class="fa fa-shopping-bag"></i> Browse Shop
                </a>
            </div>
            <div class="col-md mb-2">
                <a href="Categories.aspx" class="btn btn-outline-purple btn-lg btn-block">
                    <i class="fa fa-th-large"></i> View Categories
                </a>
            </div>
            <div class="col-md mb-2">
                <a href="Cart.aspx" class="btn btn-purple btn-lg btn-block">
                    <i class="fa fa-shopping-cart"></i> My Cart
                </a>
            </div>
            <div class="col-md mb-2">
                <a href="Orders.aspx" class="btn btn-outline-purple btn-lg btn-block">
                    <i class="fa fa-list-alt"></i> My Orders
                </a>
            </div>
            <div class="col-md mb-2">
                <a href="Feedback.aspx" class="btn btn-purple btn-lg btn-block">
                    <i class="fa fa-envelope-o"></i> Give Feedback
                </a>
            </div>
        </div>
    </div>

    <!-- Footer Info -->
    <div class="mt-4">
        <uc:FooterInfo runat="server" ID="ucFooterInfo" />
    </div>

</asp:Content>
