<%@ Page Title="Error" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="BloomBeauty.ErrorPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="text-center py-5">
        <i class="fa fa-exclamation-triangle fa-4x text-warning mb-3"></i>
        <h2>Oops! Something went wrong</h2>
        <p class="text-muted">The page you are looking for might not exist or an error occurred.</p>
        <a href="Default.aspx" class="btn btn-purple mt-3"><i class="fa fa-home"></i> Back to Home</a>
    </div>
</asp:Content>
