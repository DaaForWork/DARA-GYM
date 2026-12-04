using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

namespace DARA_GYM
{
    public partial class Membership : System.Web.UI.Page
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["DaraGymConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MemberID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadMember();
            }
        }

        private void LoadMember()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT FullName, Email, Membership
                                 FROM Members
                                 WHERE MemberID = @MemberID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@MemberID", SqlDbType.Int)
                        .Value = Convert.ToInt32(Session["MemberID"]);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtFullName.Text = reader["FullName"].ToString();
                            txtEmail.Text = reader["Email"].ToString();
                            ddlMembership.SelectedValue =
                                reader["Membership"].ToString();
                        }
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text.Trim().Length < 3 ||
                txtFullName.Text.Trim().Length > 100)
            {
                lblMessage.ForeColor = Color.IndianRed;
                lblMessage.Text = "Please enter a valid full name.";
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Members
                                 SET FullName = @FullName,
                                     Membership = @Membership
                                 WHERE MemberID = @MemberID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100)
                        .Value = txtFullName.Text.Trim();

                    cmd.Parameters.Add("@Membership", SqlDbType.NVarChar, 50)
                        .Value = ddlMembership.SelectedValue;

                    cmd.Parameters.Add("@MemberID", SqlDbType.Int)
                        .Value = Convert.ToInt32(Session["MemberID"]);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Session["FullName"] = txtFullName.Text.Trim();

            lblMessage.ForeColor = Color.LimeGreen;
            lblMessage.Text = "Membership updated successfully!";
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"DELETE FROM Members
                                 WHERE MemberID = @MemberID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@MemberID", SqlDbType.Int)
                        .Value = Convert.ToInt32(Session["MemberID"]);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Session.Clear();
            Session.Abandon();

            Response.Redirect("Signup.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("Login.aspx");
        }
    }
}