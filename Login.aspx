<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="DARA_GYM.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section>
        <h2>Login to Your Account</h2>

        <img src="images/login.jpg" alt="DARA GYM" class="page-image" />

        <p>Welcome back to DARA GYM.</p>

        <div style="max-width: 500px;">

            <label>Email Address</label>
            <br />

            <asp:TextBox ID="txtEmail" runat="server"
                TextMode="Email" MaxLength="150" />

            <br /><br />

            <label>Password</label>
            <br />

            <asp:TextBox ID="txtPassword" runat="server"
                TextMode="Password" MaxLength="128" />

            <br /><br />

            <asp:Button ID="btnLogin" runat="server"
                Text="Login"
                OnClick="btnLogin_Click"
                CssClass="login-button" />

            <br /><br />

            <asp:Label ID="lblMessage" runat="server" />

            <p>
                Don't have an account?
                <a href="Signup.aspx">Sign Up</a>
            </p>

        </div>
    </section>

</asp:Content>