<%@ Page Title="Feedback" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Feedback.aspx.cs" Inherits="BloomBeauty.Feedback" %>
<%@ Register Src="~/Controls/HeaderBanner.ascx" TagPrefix="uc" TagName="HeaderBanner" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header Banner -->
    <uc:HeaderBanner runat="server" ID="ucHeaderBanner" Title="Feedback" Subtitle="We value your comments and suggestions" />

    <div class="row justify-content-center mt-4">
        <div class="col-md-8">

            <!-- Success Message -->
            <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
                <div class="text-center py-5">
                    <i class="fa fa-check-circle fa-3x text-success mb-3"></i>
                    <h4 class="text-success">Thank You!</h4>
                    <p class="text-muted">Your feedback has been submitted successfully. We appreciate your comments and suggestions!</p>
                    <asp:Button ID="btnSendAnother" runat="server" Text="Send Another Feedback"
                        CssClass="btn btn-purple" OnClick="btnSendAnother_Click" CausesValidation="false" />
                </div>
            </asp:Panel>

            <!-- Feedback Form -->
            <asp:Panel ID="pnlForm" runat="server">
                <div class="card shadow-sm" style="border-radius: 10px;">
                    <div class="card-header bg-purple text-white">
                        <h5 class="mb-0"><i class="fa fa-envelope-o"></i> Send Us Your Feedback</h5>
                    </div>
                    <div class="card-body p-4">

                        <div class="form-group">
                            <label class="font-weight-bold"><i class="fa fa-user"></i> Your Name</label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter your full name"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                                ErrorMessage="Name is required." CssClass="text-danger small" Display="Dynamic"
                                ValidationGroup="Feedback" />
                        </div>

                        <div class="form-group">
                            <label class="font-weight-bold"><i class="fa fa-envelope"></i> Email Address</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter your email address"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                ErrorMessage="Email is required." CssClass="text-danger small" Display="Dynamic"
                                ValidationGroup="Feedback" />
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                                ValidationExpression="^[\w\.-]+@[\w\.-]+\.\w{2,}$"
                                ErrorMessage="Please enter a valid email address." CssClass="text-danger small" Display="Dynamic"
                                ValidationGroup="Feedback" />
                        </div>

                        <div class="form-group">
                            <label class="font-weight-bold"><i class="fa fa-tag"></i> Subject</label>
                            <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" placeholder="Enter subject"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSubject" runat="server" ControlToValidate="txtSubject"
                                ErrorMessage="Subject is required." CssClass="text-danger small" Display="Dynamic"
                                ValidationGroup="Feedback" />
                        </div>

                        <div class="form-group">
                            <label class="font-weight-bold"><i class="fa fa-comment"></i> Message</label>
                            <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" TextMode="MultiLine"
                                Rows="5" placeholder="Enter your message or feedback"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvMessage" runat="server" ControlToValidate="txtMessage"
                                ErrorMessage="Message is required." CssClass="text-danger small" Display="Dynamic"
                                ValidationGroup="Feedback" />
                        </div>

                        <asp:Button ID="btnSendFeedback" runat="server" Text="Send Feedback"
                            CssClass="btn btn-purple btn-lg" OnClick="btnSendFeedback_Click"
                            ValidationGroup="Feedback" />

                    </div>
                </div>
            </asp:Panel>

        </div>
    </div>

</asp:Content>
