using System;
using System.Data;
using System.Text;
using System.Security.Cryptography;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace CineKuma
{
    public partial class Register : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string username = txtUsername.Text.Trim();
            string fullName = txtUserFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string pwd = txtPassword.Text;

            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();

                    // Ensure sequence exists; if not, create starting after current max USER_ID
                    try
                    {
                        using (OracleCommand chk = new OracleCommand("SELECT COUNT(*) FROM USER_SEQUENCES WHERE SEQUENCE_NAME='USERS_SEQ'", con))
                        {
                            int seqExists = Convert.ToInt32(chk.ExecuteScalar());
                            if (seqExists == 0)
                            {
                                int maxId = Convert.ToInt32(new OracleCommand("SELECT NVL(MAX(TO_NUMBER(USER_ID)),0) FROM USERS", con).ExecuteScalar());
                                string createSeq = $"CREATE SEQUENCE USERS_SEQ START WITH {maxId + 1} INCREMENT BY 1 NOCACHE";
                                using (OracleCommand cseq = new OracleCommand(createSeq, con)) { cseq.ExecuteNonQuery(); }
                            }
                        }
                    }
                    catch (Exception) { /* ignore sequence creation errors */ }

                    // Database schema changes (like adding PASSWORD) should be handled via migration, not at runtime.
                    // We assume `PASSWORD` column exists and is managed by DB migrations.

                    // Check if email or username already exists
                    using (OracleCommand chk = new OracleCommand("SELECT COUNT(*) FROM USERS WHERE USER_EMAIL = :email OR USERNAME = :uname", con))
                    {
                        chk.Parameters.Add(new OracleParameter("email", email));
                        chk.Parameters.Add(new OracleParameter("uname", username));
                        int count = Convert.ToInt32(chk.ExecuteScalar());
                        if (count > 0)
                        {
                            lblMessage.Text = "Email or username already registered.";
                            lblMessage.CssClass = "text-danger";
                            return;
                        }
                    }

                    string stored = AuthHelper.CreatePasswordHash(pwd);

                    // Let the database fill REGISTERED_DATE via DEFAULT SYSDATE
                    using (OracleCommand ins = new OracleCommand("INSERT INTO USERS (USER_ID, USERNAME, USER_FULL_NAME, USER_EMAIL, USER_PHONE, PASSWORD) VALUES (USERS_SEQ.NEXTVAL, :uname, :ufullname, :email, :phone, :pwd) RETURNING USER_ID INTO :id", con))
                    {
                        ins.Parameters.Add(new OracleParameter("uname", username));
                        ins.Parameters.Add(new OracleParameter("ufullname", fullName));
                        ins.Parameters.Add(new OracleParameter("email", email));
                        ins.Parameters.Add(new OracleParameter("phone", phone));
                        ins.Parameters.Add(new OracleParameter("pwd", stored));

                        var idParam = new OracleParameter("id", Oracle.ManagedDataAccess.Client.OracleDbType.Int32);
                        idParam.Direction = System.Data.ParameterDirection.Output;
                        ins.Parameters.Add(idParam);

                        ins.ExecuteNonQuery();
                        // string id = idParam.Value.ToString(); // available if needed
                    }
                }

                // Registration succeeded; redirect user to login page
                Response.Redirect("Login.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "text-danger";
            }
        }

    }
} 
