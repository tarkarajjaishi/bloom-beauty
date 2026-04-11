<%@ Page Title="Manage Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageUsers.aspx.cs" Inherits="BloomBeauty.Admin.ManageUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="text-purple"><i class="fa fa-users"></i> Manage Users</h3>
        <a href="Dashboard.aspx" class="btn btn-outline-secondary"><i class="fa fa-arrow-left"></i> Back to Dashboard</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert alert-info d-block" />

    <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="false"
        CssClass="table table-bordered gridview-style" GridLines="None"
        DataKeyNames="Id"
        OnRowCommand="gvUsers_RowCommand">
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" />
            <asp:TemplateField HeaderText="Username">
                <ItemTemplate>
                    <%# Eval("Username") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Full Name">
                <ItemTemplate>
                    <%# Eval("FullName") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Email">
                <ItemTemplate>
                    <%# Eval("Email") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Role">
                <ItemTemplate>
                    <span class='badge <%# GetRoleBadgeClass(Eval("Role").ToString()) %>'>
                        <%# Eval("Role") %>
                    </span>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Created Date">
                <ItemTemplate>
                    <%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Edit Role">
                <ItemTemplate>
                    <div class="form-inline">
                        <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control form-control-sm mr-1">
                            <asp:ListItem Value="User" Text="User" />
                            <asp:ListItem Value="Manager" Text="Manager" />
                            <asp:ListItem Value="Admin" Text="Admin" />
                        </asp:DropDownList>
                        <asp:Button ID="btnUpdateRole" runat="server" Text="Update" CssClass="btn btn-sm btn-info"
                            CommandName="UpdateRole" CommandArgument='<%# Eval("Id") %>' />
                    </div>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Delete">
                <ItemTemplate>
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-sm btn-danger"
                        CommandName="DeleteUser" CommandArgument='<%# Eval("Id") %>'
                        OnClientClick="return confirm('Are you sure you want to delete this user?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <div class="text-center py-4 text-muted">
                <i class="fa fa-users fa-2x mb-2"></i>
                <p>No users found.</p>
            </div>
        </EmptyDataTemplate>
    </asp:GridView>

</asp:Content>
