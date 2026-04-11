<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="HeaderBanner.ascx.cs" Inherits="BloomBeauty.Controls.HeaderBanner" %>

<div class="banner-section text-white text-center py-5" style="background: linear-gradient(135deg, #8B5CF6, #D946EF); border-radius: 10px;">
    <h1 class="display-4"><i class="fa fa-leaf"></i> <asp:Literal ID="litTitle" runat="server" /></h1>
    <p class="lead"><asp:Literal ID="litSubtitle" runat="server" /></p>
</div>
