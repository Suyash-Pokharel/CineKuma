using System;
using System.Text;
using System.Linq;
using System.Security.Cryptography;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace CineKuma
{
    public partial class Login : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmail.Text.Trim();
            string pwd = txtPassword.Text;

            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();
                    using (OracleCommand cmd = new OracleCommand("SELECT USER_ID, USER_FULL_NAME, PASSWORD FROM USERS WHERE USER_EMAIL = :email", con))
                    {
                        cmd.Parameters.Add(new OracleParameter("email", email));
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                string stored = rdr["PASSWORD"].ToString();
                                if (AuthHelper.VerifyPassword(pwd, stored))
                                {
                                    Session["UserId"] = rdr["USER_ID"].ToString();
                                    Session["UserName"] = rdr["USER_FULL_NAME"].ToString();
                                    Response.Redirect("Default.aspx");
                                    return;
                                }
                            }

                            lblMessage.Text = "Invalid email or password.";
                            lblMessage.CssClass = "text-danger";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "text-danger";
            }
        }

        // Password verification handled by AuthHelper
    }
}
