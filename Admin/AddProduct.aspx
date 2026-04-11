<%@ Page Title="Add Product" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddProduct.aspx.cs" Inherits="BloomBeauty.Admin.AddProduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="text-purple"><i class="fa fa-plus-circle"></i> Add Product</h3>
        <a href="ManageProducts.aspx" class="btn btn-outline-secondary"><i class="fa fa-arrow-left"></i> Back to Products</a>
    </div>

    <div class="row">
        <div class="col-md-8">
            <div class="card">
                <div class="card-header bg-purple text-white">
                    <i class="fa fa-shopping-bag"></i> Product Details
                </div>
                <div class="card-body">

                    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert alert-danger d-block" />

                    <div class="form-group">
                        <label><i class="fa fa-tag"></i> Product Name <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter product name" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                            ErrorMessage="Product name is required." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label><i class="fa fa-align-left"></i> Description</label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"
                            placeholder="Enter product description" />
                    </div>

                    <div class="form-group">
                        <label><i class="fa fa-money"></i> Price (Rs.) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" placeholder="Enter price" />
                        <asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtPrice"
                            ErrorMessage="Price is required." CssClass="text-danger small" Display="Dynamic" />
                        <asp:RangeValidator ID="rvPrice" runat="server" ControlToValidate="txtPrice"
                            MinimumValue="1" MaximumValue="999999" Type="Double"
                            ErrorMessage="Price must be between 1 and 999999." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label><i class="fa fa-th-large"></i> Category <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="ddlCategory"
                            InitialValue="" ErrorMessage="Please select a category." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label><i class="fa fa-image"></i> Image URL</label>
                        <asp:TextBox ID="txtImageUrl" runat="server" CssClass="form-control" placeholder="Enter image URL (e.g., ~/Images/product.jpg)" />
                    </div>

                    <div class="form-group mt-4">
                        <asp:Button ID="btnAddProduct" runat="server" Text="Add Product" CssClass="btn btn-purple btn-block"
                            OnClick="btnAddProduct_Click" />
                    </div>

                </div>
            </div>
        </div>
    </div>

</asp:Content>
