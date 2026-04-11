<%@ Page Title="Add Category" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddCategory.aspx.cs" Inherits="BloomBeauty.Admin.AddCategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="text-purple"><i class="fa fa-plus-circle"></i> Add Category</h3>
        <a href="ManageCategories.aspx" class="btn btn-outline-secondary"><i class="fa fa-arrow-left"></i> Back to Categories</a>
    </div>

    <div class="row">
        <div class="col-md-8">
            <div class="card">
                <div class="card-header bg-purple text-white">
                    <i class="fa fa-th-large"></i> Category Details
                </div>
                <div class="card-body">

                    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert alert-danger d-block" />

                    <div class="form-group">
                        <label><i class="fa fa-tag"></i> Category Name <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter category name" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                            ErrorMessage="Category name is required." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label><i class="fa fa-align-left"></i> Description <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"
                            placeholder="Enter category description" />
                        <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription"
                            ErrorMessage="Description is required." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label><i class="fa fa-image"></i> Image URL</label>
                        <asp:TextBox ID="txtImageUrl" runat="server" CssClass="form-control" placeholder="Enter image URL (e.g., ~/Images/category.jpg)" />
                    </div>

                    <div class="form-group mt-4">
                        <asp:Button ID="btnAddCategory" runat="server" Text="Add Category" CssClass="btn btn-purple btn-block"
                            OnClick="btnAddCategory_Click" />
                    </div>

                </div>
            </div>
        </div>
    </div>

</asp:Content>
