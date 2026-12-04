
<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="DARA_GYM._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <section id="home">
        <h2>Welcome to DARA</h2>

        <p id="welcomeMessage"></p>

        <p>
            DARA is a gym membership website that helps
            people explore membership plans and start their
            fitness journey.
        </p>

        <p>
            Our goal is to make gym memberships simple,
            affordable, and accessible to everyone.
        </p>

        <a href="Signup.aspx">Join Now</a>
    </section>

    <section>
        <h2>Explore DARA GYM</h2>
        <p>Click the image to learn more about us.</p>

        <img id="gymImage" src="images/gym.jpg"
             alt="DARA Gym equipment"
             usemap="#gymmap" class="gym-image" />

        <map name="gymmap">
            <area shape="default" href="About.aspx"
                  alt="Learn more about DARA GYM" />
        </map>

        <button type="button" onclick="changeGymImage()">
            Change Gym Image
        </button>

        <button type="button" onclick="changeTextColor()">
            Change Text Color
        </button>

        <button type="button" onclick="toggleGymInfo()">
            Show / Hide Gym Info
        </button>

        <p id="extraInfo" style="display: none;">
            DARA GYM offers modern equipment, flexible
            membership plans, and a comfortable workout environment.
        </p>
    </section>

    <section id="benefits">
        <h2>Why Choose DARA?</h2>

        <ul>
            <li>Modern gym equipment</li>
            <li>Affordable membership plans</li>
            <li>Professional fitness trainers</li>
            <li>Flexible workout schedules</li>
        </ul>
    </section>

    <section id="plans">
        <h2>Membership Plans</h2>

        <table border="1">
            <tr>
                <th>Plan</th>
                <th>Duration</th>
                <th>Price</th>
            </tr>
            <tr>
                <td>Basic</td>
                <td>1 Month</td>
                <td>150 SAR</td>
            </tr>
            <tr>
                <td>Standard</td>
                <td>3 Months</td>
                <td>400 SAR</td>
            </tr>
            <tr>
                <td>Premium</td>
                <td>12 Months</td>
                <td>1200 SAR</td>
            </tr>
        </table>
    </section>

    <article>
        <h2>Start Your Fitness Journey</h2>

        <p>
            Join DARA today and choose the membership
            plan that works best for your goals.
        </p>
    </article>

    <a href="#home">Back to Top</a>

    <script src="script.js"></script>

    <script>
        console.log("Welcome to DARA GYM!");
    </script>

</asp:Content>
