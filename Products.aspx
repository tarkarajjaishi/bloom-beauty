<%@ Page Title="Shop" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="BloomBeauty.Products" %>
<%@ Register Src="~/Controls/HeaderBanner.ascx" TagPrefix="uc" TagName="HeaderBanner" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header Banner -->
    <uc:HeaderBanner runat="server" ID="ucHeaderBanner" Title="Our Products" Subtitle="Browse our premium beauty collection" />

    <!-- Category Filter -->
    <div class="row mb-4 mt-3">
        <div class="col-md-4">
            <div class="form-group">
                <label class="font-weight-bold text-purple"><i class="fa fa-filter"></i> Filter by Category</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                </asp:DropDownList>
            </div>
        </div>
        <div class="col-md-8 text-right pt-4">
            <asp:Label ID="lblProductCount" runat="server" CssClass="text-muted"></asp:Label>
        </div>
    </div>

    <!-- Products DataList -->
    <div class="row">
    <asp:Repeater ID="dlProducts" runat="server">
        <ItemTemplate>
            <div class="col-md-4 mb-4">
                <div class="card h-100 shadow-sm product-card">
                    <img src='<%# Eval("ImageUrl") %>' class="card-img-top" alt='<%# Eval("Name") %>'
                         style="height: 200px; object-fit: cover;"
                         onerror="this.src='https://via.placeholder.com/400x200?text=No+Image'" />
                    <div class="card-body d-flex flex-column">
                        <h5 class="card-title"><%# Eval("Name") %></h5>
                        <p class="text-muted small"><%# Eval("Description").ToString().Length > 80 ? Eval("Description").ToString().Substring(0, 80) + "..." : Eval("Description") %></p>
                        <div class="mt-auto">
                            <span class="h5 text-purple">Rs. <%# Eval("Price", "{0:N2}") %></span>
                            <a href='ProductDetails.aspx?id=<%# Eval("Id") %>' class="btn btn-purple btn-sm float-right">
                                <i class="fa fa-eye"></i> View Details
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
    </div>

    <!-- Empty Message -->
    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <div class="text-center py-5">
            <i class="fa fa-shopping-bag fa-3x text-muted mb-3"></i>
            <h4 class="text-muted">No products found</h4>
            <p class="text-muted">Try selecting a different category or check back later.</p>
            <a href="Products.aspx" class="btn btn-purple">View All Products</a>
        </div>
    </asp:Panel>

</asp:Content>
