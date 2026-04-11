<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="BloomBeauty.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row justify-content-center mt-4">
        <div class="col-md-8">

            <h3 class="text-purple mb-4"><i class="fa fa-user"></i> My Profile</h3>

            <asp:Label ID="lblSuccess" runat="server" CssClass="alert alert-success d-block" Visible="false"></asp:Label>
            <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false"></asp:Label>

            <!-- Profile Information Card -->
            <div class="card shadow-sm mb-4" style="border-radius: 10px;">
                <div class="card-header bg-purple text-white">
                    <h5 class="mb-0"><i class="fa fa-id-card"></i> Profile Information</h5>
                </div>
                <div class="card-body p-4">

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-user"></i> Full Name</label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                            ErrorMessage="Full name is required" CssClass="text-danger small" Display="Dynamic" ValidationGroup="Profile" />
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-user-circle"></i> Username</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#e9ecef"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-envelope"></i> Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Email is required" CssClass="text-danger small" Display="Dynamic" ValidationGroup="Profile" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                            ValidationExpression="^[\w\.-]+@[\w\.-]+\.\w{2,}$"
                            ErrorMessage="Please enter a valid email address" CssClass="text-danger small" Display="Dynamic" ValidationGroup="Profile" />
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-phone"></i> Phone</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold"><i class="fa fa-map-marker"></i> Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    </div>

                    <asp:Button ID="btnUpdateProfile" runat="server" Text="Update Profile" CssClass="btn btn-purple"
                        OnClick="btnUpdateProfile_Click" ValidationGroup="Profile" />
                </div>
            </div>

            <!-- Change Password Card -->
            <div class="card shadow-sm mb-4" style="border-radius: 10px;">
                <div class="card-header bg-purple text-white">
                    <h5 class="mb-0"><i class="fa fa-lock"></i> Change Password</h5>
                </div>
                <div class="card-body p-4">

                    <asp:Label ID="lblPasswordSuccess" runat="server" CssClass="alert alert-success d-block" Visible="false"></asp:Label>
                    <asp:Label ID="lblPasswordError" runat="server" CssClass="alert alert-danger d-block" Visible="false"></asp:Label>

                    <div class="form-group">
                        <label class="font-weight-bold">Current Password</label>
                        <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCurrentPassword" runat="server" ControlToValidate="txtCurrentPassword"
                            ErrorMessage="Current password is required" CssClass="text-danger small" Display="Dynamic" ValidationGroup="Password" />
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold">New Password</label>
                        <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                            ErrorMessage="New password is required" CssClass="text-danger small" Display="Dynamic" ValidationGroup="Password" />
                    </div>

                    <div class="form-group">
                        <label class="font-weight-bold">Confirm New Password</label>
                        <asp:TextBox ID="txtConfirmNewPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvConfirmNewPassword" runat="server" ControlToValidate="txtConfirmNewPassword"
                            ErrorMessage="Please confirm your new password" CssClass="text-danger small" Display="Dynamic" ValidationGroup="Password" />
                        <asp:CompareValidator ID="cvNewPassword" runat="server" ControlToValidate="txtConfirmNewPassword"
                            ControlToCompare="txtNewPassword" ErrorMessage="Passwords do not match"
                            CssClass="text-danger small" Display="Dynamic" ValidationGroup="Password" />
                    </div>

                    <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" CssClass="btn btn-purple"
                        OnClick="btnChangePassword_Click" ValidationGroup="Password" />
                </div>
            </div>

        </div>
    </div>

</asp:Content>
