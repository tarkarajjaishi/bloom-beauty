<%@ Page Title="Manage Categories" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageCategories.aspx.cs" Inherits="BloomBeauty.Admin.ManageCategories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="text-purple"><i class="fa fa-th-large"></i> Manage Categories</h3>
        <a href="AddCategory.aspx" class="btn btn-purple"><i class="fa fa-plus"></i> Add New Category</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert alert-info d-block" />

    <asp:GridView ID="gvCategories" runat="server" AutoGenerateColumns="false"
        CssClass="table table-bordered gridview-style" GridLines="None"
        DataKeyNames="Id"
        OnRowEditing="gvCategories_RowEditing"
        OnRowUpdating="gvCategories_RowUpdating"
        OnRowCancelingEdit="gvCategories_RowCancelingEdit"
        OnRowDeleting="gvCategories_RowDeleting">
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="true" />
            <asp:TemplateField HeaderText="Image">
                <ItemTemplate>
                    <img src='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>' alt="Category" style="width:50px;height:50px;object-fit:cover;" class="rounded" />
                </ItemTemplate>
                <EditItemTemplate>
                    <img src='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>' alt="Category" style="width:50px;height:50px;object-fit:cover;" class="rounded" />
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
            <asp:TemplateField HeaderText="Description">
                <ItemTemplate>
                    <%# Eval("Description") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtEditDescription" runat="server" Text='<%# Bind("Description") %>' CssClass="form-control form-control-sm" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Products">
                <ItemTemplate>
                    <span class="badge badge-info"><%# Eval("ProductCount") %></span>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowEditButton="true" ButtonType="Button"
                EditText="Edit" UpdateText="Update" CancelText="Cancel"
                ControlStyle-CssClass="btn btn-sm btn-info mr-1" />
            <asp:TemplateField HeaderText="Delete">
                <ItemTemplate>
                    <asp:Button ID="btnDelete" runat="server" CommandName="Delete"
                        Text="Delete" CssClass="btn btn-sm btn-danger"
                        OnClientClick="return confirm('Are you sure you want to delete this category?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <div class="text-center py-4 text-muted">
                <i class="fa fa-th-large fa-2x mb-2"></i>
                <p>No categories found. <a href="AddCategory.aspx">Add your first category</a>.</p>
            </div>
        </EmptyDataTemplate>
    </asp:GridView>

</asp:Content>
