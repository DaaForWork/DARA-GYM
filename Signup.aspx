
<%@ Page Title="Sign Up" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="DARA_GYM.Signup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section>
        <h2>Create Your Account</h2>

        <img src="images/signup.jpg"
             alt="Join DARA GYM"
             class="page-image"
             usemap="#signupmap" />

        <map name="signupmap">
            <area shape="default" href="About.aspx"
                  alt="About DARA GYM" />
        </map>

        <p>Join DARA GYM and start your fitness journey.</p>

        <div class="member-form">

            <label>Full Name</label>
            <asp:TextBox ID="txtFullName" runat="server"
                MaxLength="100" />
            <br /><br />

            <label>Email Address</label>
            <asp:TextBox ID="txtEmail" runat="server"
                TextMode="Email" MaxLength="150" />
            <br /><br />

            <label>Password</label>
            <asp:TextBox ID="txtPassword" runat="server"
                TextMode="Password" />
            <br /><br />

            <label>Confirm Password</label>
            <asp:TextBox ID="txtConfirmPassword" runat="server"
                TextMode="Password" />
            <br /><br />

            <label>Membership Plan</label>

            <asp:DropDownList ID="ddlMembership" runat="server">
                <asp:ListItem Value="">Select Membership</asp:ListItem>
                <asp:ListItem Value="Basic">Basic - 150 SAR</asp:ListItem>
                <asp:ListItem Value="Standard">Standard - 400 SAR</asp:ListItem>
                <asp:ListItem Value="Premium">Premium - 1200 SAR</asp:ListItem>
            </asp:DropDownList>

            <br /><br />

            <asp:CheckBox ID="chkTerms" runat="server"
                Text="I agree to the terms and conditions." />

            <br /><br />

            <button type="submit" id="btnSignup"
                runat="server" onserverclick="btnSignup_Click">
                Create Account
            </button>

            <br /><br />

            <asp:Label ID="lblMessage" runat="server" />

            <p>
                Already have an account?
                <a href="Login.aspx">Login</a>
            </p>

        </div>
    </section>

</asp:Content>
