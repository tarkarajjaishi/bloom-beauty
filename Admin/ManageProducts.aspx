<%@ Page Title="Manage Products" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageProducts.aspx.cs" Inherits="BloomBeauty.Admin.ManageProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="text-purple"><i class="fa fa-shopping-bag"></i> Manage Products</h3>
        <a href="AddProduct.aspx" class="btn btn-purple"><i class="fa fa-plus"></i> Add New Product</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert alert-info d-block" />

    <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="false"
        CssClass="table table-bordered gridview-style" GridLines="None"
        DataKeyNames="Id"
        OnRowEditing="gvProducts_RowEditing"
        OnRowUpdating="gvProducts_RowUpdating"
        OnRowCancelingEdit="gvProducts_RowCancelingEdit"
        OnRowDeleting="gvProducts_RowDeleting">
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="true" />
            <asp:TemplateField HeaderText="Image">
                <ItemTemplate>
                    <img src='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>' alt="Product" style="width:50px;height:50px;object-fit:cover;" class="rounded" />
                </ItemTemplate>
                <EditItemTemplate>
                    <img src='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>' alt="Product" style="width:50px;height:50px;object-fit:cover;" class="rounded" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Name">
                <ItemTemplate>
                    <%# Eval("Name") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtEditName" runat="server" Text='<%# Bind("Name") %>' CssClass="form-control form-control-sm" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Category">
                <ItemTemplate>
                    <%# Eval("CategoryName") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <%# Eval("CategoryName") %>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Price (Rs.)">
                <ItemTemplate>
                    Rs. <%# Eval("Price", "{0:N2}") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtEditPrice" runat="server" Text='<%# Bind("Price") %>' CssClass="form-control form-control-sm" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Created Date">
                <ItemTemplate>
                    <%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowEditButton="true" ButtonType="Button"
                EditText="Edit" UpdateText="Update" CancelText="Cancel"
                ControlStyle-CssClass="btn btn-sm btn-info mr-1" />
            <asp:TemplateField HeaderText="Delete">
                <ItemTemplate>
                    <asp:Button ID="btnDelete" runat="server" CommandName="Delete"
                        Text="Delete" CssClass="btn btn-sm btn-danger"
                        OnClientClick="return confirm('Are you sure you want to delete this product?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <div class="text-center py-4 text-muted">
                <i class="fa fa-shopping-bag fa-2x mb-2"></i>
                <p>No products found. <a href="AddProduct.aspx">Add your first product</a>.</p>
            </div>
        </EmptyDataTemplate>
    </asp:GridView>

</asp:Content>
