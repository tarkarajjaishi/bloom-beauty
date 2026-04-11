<%@ Page Title="Categories" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="BloomBeauty.Categories" %>
<%@ Register Src="~/Controls/HeaderBanner.ascx" TagPrefix="uc" TagName="HeaderBanner" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header Banner -->
    <uc:HeaderBanner runat="server" ID="ucHeaderBanner" Title="Categories" Subtitle="Browse by category" />

    <!-- Categories DataList -->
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

</asp:Content>
