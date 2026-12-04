
<%@ Page Title="About Us" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="DARA_GYM.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <section>
        <h2>About DARA GYM</h2>

        <img src="images/about.jpg"
             alt="About DARA GYM"
             class="page-image"
             usemap="#aboutmap" />

        <map name="aboutmap">
            <area shape="default" href="About.aspx"
                  alt="About DARA GYM" />
        </map>

        <p>
            DARA GYM is a fitness center that helps people
            achieve their health and fitness goals.
        </p>
    </section>

    <section>
        <h2>Our Mission</h2>

        <p>
            Our mission is to provide a comfortable and
            motivating environment for everyone.
        </p>
    </section>

    <section>
        <h2>Our Services</h2>

        <ul>
            <li>Modern gym equipment</li>
            <li>Professional fitness trainers</li>
            <li>Flexible membership plans</li>
            <li>Strength and cardio training</li>
        </ul>
    </section>

    <section>
        <h2>Join DARA GYM</h2>

        <p>Start your fitness journey with us today.</p>

        <a href="Signup.aspx">Become a Member</a>
    </section>

</asp:Content>
