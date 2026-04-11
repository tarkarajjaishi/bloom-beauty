<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="BloomBeauty.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row justify-content-center mt-4">
        <div class="col-md-6">
            <div class="card shadow-sm" style="border-radius: 10px;">
                <div class="card-body p-4">
                    <h3 class="text-center text-purple mb-4"><i class="fa fa-user-plus"></i> Register</h3>

                    <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block text-center mb-3" Visible="false"></asp:Label>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-user"></i> Full Name</label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Enter your full name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                            ErrorMessage="Full name is required" CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-user-circle"></i> Username</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Choose a username"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                            ErrorMessage="Username is required" CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-envelope"></i> Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter your email"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Email is required" CssClass="text-danger small" Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                            ValidationExpression="^[\w\.-]+@[\w\.-]+\.\w{2,}$"
                            ErrorMessage="Please enter a valid email address" CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-phone"></i> Phone</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Enter your phone number"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-map-marker"></i> Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter your address"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-lock"></i> Password</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Choose a password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                            ErrorMessage="Password is required" CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-lock"></i> Confirm Password</label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Confirm your password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                            ErrorMessage="Please confirm your password" CssClass="text-danger small" Display="Dynamic" />
                        <asp:CompareValidator ID="cvPassword" runat="server" ControlToValidate="txtConfirmPassword"
                            ControlToCompare="txtPassword" ErrorMessage="Passwords do not match"
                            CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-purple btn-block mt-3" OnClick="btnRegister_Click" />

                    <div class="text-center mt-3">
                        <p class="text-muted">Already have an account? <a href="Login.aspx" class="text-purple font-weight-bold">Login here</a></p>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
