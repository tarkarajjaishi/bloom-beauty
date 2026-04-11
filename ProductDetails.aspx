<%@ Page Title="Product Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="BloomBeauty.ProductDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Product Detail Panel -->
    <asp:Panel ID="pnlProduct" runat="server">
        <div class="row mt-3">
            <!-- Product Image -->
            <div class="col-md-5 mb-4">
                <div class="card shadow-sm">
                    <asp:Image ID="imgProduct" runat="server" CssClass="card-img-top" Style="max-height: 450px; object-fit: cover;" />
                </div>
            </div>

            <!-- Product Info -->
            <div class="col-md-7">
                <nav aria-label="breadcrumb">
                    <ol class="breadcrumb bg-light">
                        <li class="breadcrumb-item"><a href="Default.aspx" class="text-purple">Home</a></li>
                        <li class="breadcrumb-item"><a href="Products.aspx" class="text-purple">Shop</a></li>
                        <li class="breadcrumb-item">
                            <asp:HyperLink ID="lnkCategory" runat="server" CssClass="text-purple"></asp:HyperLink>
                        </li>
                        <li class="breadcrumb-item active">
                            <asp:Literal ID="litBreadcrumbName" runat="server" />
                        </li>
                    </ol>
                </nav>

                <h2 class="font-weight-bold"><asp:Literal ID="litProductName" runat="server" /></h2>
                <p class="text-muted mb-1">
                    <i class="fa fa-tag"></i> Category:
                    <asp:Literal ID="litCategoryName" runat="server" />
                </p>
                <hr />
                <h3 class="text-purple font-weight-bold">Rs. <asp:Literal ID="litPrice" runat="server" /></h3>
                <hr />
                <p class="lead"><asp:Literal ID="litDescription" runat="server" /></p>

                <div class="mt-4">
                    <div class="form-inline">
                        <label class="mr-2 font-weight-bold">Quantity:</label>
                        <asp:DropDownList ID="ddlQuantity" runat="server" CssClass="form-control mr-3">
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                            <asp:ListItem Value="6">6</asp:ListItem>
                            <asp:ListItem Value="7">7</asp:ListItem>
                            <asp:ListItem Value="8">8</asp:ListItem>
                            <asp:ListItem Value="9">9</asp:ListItem>
                            <asp:ListItem Value="10">10</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnAddToCart" runat="server" Text="Add to Cart" CssClass="btn btn-purple btn-lg" OnClick="btnAddToCart_Click" />
                    </div>
                    <asp:Label ID="lblCartMessage" runat="server" CssClass="mt-2 d-block" Visible="false"></asp:Label>
                </div>

                <div class="mt-3">
                    <a href="Products.aspx" class="btn btn-outline-purple">
                        <i class="fa fa-arrow-left"></i> Continue Shopping
                    </a>
                </div>
            </div>
        </div>

        <hr class="my-5" />

        <!-- Reviews Section -->
        <div class="mt-4">
            <h3 class="mb-4"><i class="fa fa-star text-purple"></i> Customer Reviews</h3>

            <asp:Repeater ID="rptReviews" runat="server">
                <ItemTemplate>
                    <div class="card mb-3 shadow-sm">
                        <div class="card-body">
                            <div class="d-flex justify-content-between align-items-center mb-2">
                                <h6 class="mb-0 font-weight-bold">
                                    <i class="fa fa-user-circle text-purple"></i>
                                    <%# Eval("FullName") %>
                                </h6>
                                <small class="text-muted">
                                    <i class="fa fa-calendar"></i>
                                    <%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %>
                                </small>
                            </div>
                            <div class="star-rating mb-2">
                                <%# GenerateStars(Convert.ToInt32(Eval("Rating"))) %>
                            </div>
                            <p class="mb-0"><%# Eval("Comment") %></p>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Panel ID="pnlNoReviews" runat="server" Visible="false">
                <div class="text-center py-4 text-muted">
                    <i class="fa fa-comment-o fa-2x mb-2"></i>
                    <p>No reviews yet. Be the first to review this product!</p>
                </div>
            </asp:Panel>

            <!-- Write a Review (only for logged-in users) -->
            <asp:Panel ID="pnlWriteReview" runat="server" Visible="false">
                <div class="card mt-4 shadow-sm">
                    <div class="card-header bg-purple text-white">
                        <h5 class="mb-0"><i class="fa fa-pencil"></i> Write a Review</h5>
                    </div>
                    <div class="card-body">
                        <div class="form-group">
                            <label class="font-weight-bold">Rating</label>
                            <asp:DropDownList ID="ddlRating" runat="server" CssClass="form-control" Style="width: 150px;">
                                <asp:ListItem Value="5">5 - Excellent</asp:ListItem>
                                <asp:ListItem Value="4">4 - Very Good</asp:ListItem>
                                <asp:ListItem Value="3">3 - Good</asp:ListItem>
                                <asp:ListItem Value="2">2 - Fair</asp:ListItem>
                                <asp:ListItem Value="1">1 - Poor</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="form-group">
                            <label class="font-weight-bold">Your Review</label>
                            <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" placeholder="Share your experience with this product..."></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvComment" runat="server" ControlToValidate="txtComment"
                                ErrorMessage="Please enter your review comment." CssClass="validation-error" Display="Dynamic" ValidationGroup="Review" />
                        </div>
                        <asp:Button ID="btnSubmitReview" runat="server" Text="Submit Review" CssClass="btn btn-purple" OnClick="btnSubmitReview_Click" ValidationGroup="Review" />
                        <asp:Label ID="lblReviewMessage" runat="server" CssClass="ml-2" Visible="false"></asp:Label>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlLoginToReview" runat="server" Visible="false">
                <div class="card mt-4 bg-light">
                    <div class="card-body text-center">
                        <p class="mb-2">Please log in to write a review.</p>
                        <a href="Login.aspx" class="btn btn-purple"><i class="fa fa-sign-in"></i> Login</a>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </asp:Panel>

    <!-- Product Not Found -->
    <asp:Panel ID="pnlNotFound" runat="server" Visible="false">
        <div class="text-center py-5">
            <i class="fa fa-exclamation-circle fa-3x text-danger mb-3"></i>
            <h3>Product Not Found</h3>
            <p class="text-muted">The product you are looking for does not exist or has been removed.</p>
            <a href="Products.aspx" class="btn btn-purple"><i class="fa fa-arrow-left"></i> Back to Shop</a>
        </div>
    </asp:Panel>

</asp:Content>
