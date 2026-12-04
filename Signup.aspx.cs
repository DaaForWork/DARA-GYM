
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Drawing;

namespace DARA_GYM
{
    public partial class Signup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSignup_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string membership = ddlMembership.SelectedValue;

            lblMessage.ForeColor = Color.IndianRed;

            if (fullName.Length < 3 || fullName.Length > 100)
            {
                lblMessage.Text = "Please enter a valid full name.";
                return;
            }

            if (email.Length > 150 ||
                !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
            {
                lblMessage.Text = "Please enter a valid email address.";
                return;
            }

            if (password.Length < 8)
            {
                lblMessage.Text = "Password must be at least 8 characters.";
                return;
            }

            if (!Regex.IsMatch(password, @"[0-9]"))
            {
                lblMessage.Text = "Password must contain at least one number.";
                return;
            }

            if (password != confirmPassword)
            {
                lblMessage.Text = "Passwords do not match.";
                return;
            }

            if (membership != "Basic" &&
                membership != "Standard" &&
                membership != "Premium")
            {
                lblMessage.Text = "Please select a membership plan.";
                return;
            }

            if (!chkTerms.Checked)
            {
                lblMessage.Text = "Please accept the terms and conditions.";
                return;
            }

            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "DaraGymConnection"].ConnectionString;

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"INSERT INTO Members
                        (FullName, Email, PasswordHash, Membership)
                        VALUES
                        (@FullName, @Email, @PasswordHash, @Membership)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@PasswordHash",
                            HashPassword(password));
                        cmd.Parameters.AddWithValue("@Membership", membership);

                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.ForeColor = Color.LimeGreen;
                lblMessage.Text = "Account created successfully!";

                txtFullName.Text = "";
                txtEmail.Text = "";
                txtPassword.Text = "";
                txtConfirmPassword.Text = "";
                ddlMembership.SelectedIndex = 0;
                chkTerms.Checked = false;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    lblMessage.Text = "This email is already registered.";
                }
                else
                {
                    lblMessage.Text = "Database connection error.";
                }
            }
        }

        private string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 600000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }
    }
}
