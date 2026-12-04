using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Web;

namespace DARA_GYM
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HttpCookie userCookie = Request.Cookies["DaraGymUser"];

                if (userCookie != null)
                {
                    lblMessage.Text = "Welcome back, " +
                        Server.HtmlEncode(Server.UrlDecode(userCookie.Value)) + "!";
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            lblMessage.ForeColor = Color.IndianRed;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Please enter your email and password.";
                return;
            }

            string connectionString = ConfigurationManager
                .ConnectionStrings["DaraGymConnection"]
                .ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT MemberID, FullName, PasswordHash
                                     FROM Members
                                     WHERE Email = @Email";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedHash =
                                    reader["PasswordHash"].ToString();

                                if (VerifyPassword(password, storedHash))
                                {
                                    Session["MemberID"] = reader["MemberID"];
                                    Session["FullName"] = reader["FullName"].ToString();
                                    HttpCookie userCookie = new HttpCookie("DaraGymUser");
                                    userCookie.Value = Server.UrlEncode(Session["FullName"].ToString());
                                    userCookie.Expires = DateTime.Now.AddDays(7);
                                    userCookie.HttpOnly = true;
                                    userCookie.Secure = Request.IsSecureConnection;
                                    Response.Cookies.Add(userCookie);
                                    Response.Redirect("Membership.aspx");
                                    return;
                                }
                            }

                            lblMessage.Text = "Incorrect email or password.";
                        }
                    }
                }
            }
            catch (SqlException)
            {
                lblMessage.Text = "Database connection error.";
            }
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            string[] parts = storedHash.Split(':');

            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 600000, HashAlgorithmName.SHA256))
            {
                byte[] actualHash = pbkdf2.GetBytes(32);

                if (actualHash.Length != expectedHash.Length)
                    return false;

                int difference = 0;

                for (int i = 0; i < actualHash.Length; i++)
                {
                    difference |= actualHash[i] ^ expectedHash[i];
                }

                return difference == 0;
            }
        }
    }
}