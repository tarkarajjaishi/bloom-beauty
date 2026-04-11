<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="BloomBeauty.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row justify-content-center mt-5">
        <div class="col-md-5">
            <div class="card shadow-sm" style="border-radius: 10px;">
                <div class="card-body p-4">
                    <h3 class="text-center text-purple mb-4"><i class="fa fa-sign-in"></i> Login</h3>

                    <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block text-center mb-3" Visible="false"></asp:Label>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-user"></i> Username</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter your username"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                            ErrorMessage="Username is required" CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-lock"></i> Password</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter your password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                            ErrorMessage="Password is required" CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-purple btn-block mt-3" OnClick="btnLogin_Click" />

                    <div class="text-center mt-3">
                        <p class="text-muted">Don't have an account? <a href="Register.aspx" class="text-purple font-weight-bold">Register here</a></p>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
