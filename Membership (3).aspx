<%@ Page Title="My Membership" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Membership.aspx.cs" Inherits="DARA_GYM.Membership" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section>
        <h2>My Membership</h2>

        <p>View and manage your DARA GYM membership.</p>

        <asp:Label ID="lblMessage" runat="server" />

        <br /><br />

        <label>Full Name</label>
        <br />
        <asp:TextBox ID="txtFullName" runat="server" />

        <br /><br />

        <label>Email Address</label>
        <br />
        <asp:TextBox ID="txtEmail" runat="server" ReadOnly="true" />

        <br /><br />

        <label>Membership Plan</label>
        <br />

        <asp:DropDownList ID="ddlMembership" runat="server">
            <asp:ListItem Value="Basic">Basic - 150 SAR</asp:ListItem>
            <asp:ListItem Value="Standard">Standard - 400 SAR</asp:ListItem>
            <asp:ListItem Value="Premium">Premium</asp:ListItem>
        </asp:DropDownList>

        <br /><br />

        <asp:Button ID="btnUpdate" runat="server"
            Text="Update Membership"
            OnClick="btnUpdate_Click" />

        <asp:Button ID="btnDelete" runat="server"
            Text="Delete Account"
            OnClick="btnDelete_Click"
            OnClientClick="return confirm('Are you sure you want to delete your account?');"
            Style="background-color: #dc3545; color: white;" />

        <asp:Button ID="btnLogout" runat="server"
            Text="Logout"
            OnClick="btnLogout_Click" />

    </section>

</asp:Content>