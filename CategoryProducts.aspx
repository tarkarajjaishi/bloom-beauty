<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CategoryProducts.aspx.cs" Inherits="BloomBeauty.CategoryProducts" %>
<%@ Register Src="~/Controls/HeaderBanner.ascx" TagPrefix="uc" TagName="HeaderBanner" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <uc:HeaderBanner ID="banner" runat="server" />

    <asp:Panel ID="pnlProducts" runat="server">
        <div class="row">
        <asp:Repeater ID="dlProducts" runat="server">
            <ItemTemplate>
                <div class="col-md-4 mb-4">
                    <div class="card h-100 shadow-sm product-card">
                        <img src='<%# Eval("ImageUrl") %>' class="card-img-top" alt='<%# Eval("Name") %>'
                             style="height:200px; object-fit:cover;"
                             onerror="this.src='https://via.placeholder.com/400x200?text=No+Image'" />
                        <div class="card-body d-flex flex-column">
                            <h5 class="card-title"><%# Eval("Name") %></h5>
                            <p class="text-muted small"><%# Eval("Description").ToString().Length > 80 ? Eval("Description").ToString().Substring(0,80) + "..." : Eval("Description") %></p>
                            <div class="mt-auto">
                                <span class="h5 text-purple">Rs. <%# Eval("Price", "{0:N2}") %></span>
                                <a href='ProductDetails.aspx?id=<%# Eval("Id") %>' class="btn btn-purple btn-sm float-right">View Details</a>
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <div class="text-center py-5">
            <i class="fa fa-shopping-bag fa-3x text-muted mb-3"></i>
            <h4>No products in this category yet</h4>
            <a href="Products.aspx" class="btn btn-purple mt-3">Browse All Products</a>
        </div>
    </asp:Panel>
</asp:Content>
