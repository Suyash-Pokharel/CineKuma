using System;
using System.Data;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration; // Needed for ConfigurationManager

namespace CineKuma
{
    public partial class Users : System.Web.UI.Page
    {
        // ⚠️ IMPORTANT: Connection string is now managed in Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        // --- READ: Fetch user data and bind to GridView ---
        private void BindGrid()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    // Select from USERS, aliasing USER_EMAIL and USER_PHONE so GridView fields still bind to EMAIL and PHONE_NUMBER
                    string query = "SELECT USER_ID, USERNAME, USER_FULL_NAME, USER_EMAIL AS EMAIL, USER_PHONE AS PHONE_NUMBER FROM USERS ORDER BY USER_ID";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            gvUsers.DataSource = dt;
                            gvUsers.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading user data: " + ex.Message, false);
            }
        }

        // --- CREATE: Insert a new user ---
        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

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

                    // Determine password (admin may provide one, otherwise auto-generate)
                    string plainPassword = (txtPassword != null ? txtPassword.Text.Trim() : string.Empty);
                    bool generated = false;
                    if (string.IsNullOrEmpty(plainPassword))
                    {
                        plainPassword = AuthHelper.GenerateRandomPassword(12);
                        generated = true;
                    }

                    string storedPwd = AuthHelper.CreatePasswordHash(plainPassword);

                    // Let the database fill REGISTERED_DATE via DEFAULT SYSDATE
                    string query = "INSERT INTO USERS (USER_ID, USERNAME, USER_FULL_NAME, USER_EMAIL, USER_PHONE, PASSWORD) VALUES (USERS_SEQ.NEXTVAL, :uname, :ufullname, :email, :phone, :pwd) RETURNING USER_ID INTO :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("uname", txtUsername.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter("ufullname", txtUserFullName.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter("email", txtEmail.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter("phone", txtPhoneNumber.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter("pwd", storedPwd));

                        var idParam = new OracleParameter("id", Oracle.ManagedDataAccess.Client.OracleDbType.Int32);
                        idParam.Direction = System.Data.ParameterDirection.Output;
                        cmd.Parameters.Add(idParam);

                        cmd.ExecuteNonQuery();
                        // newId = Convert.ToInt32(idParam.Value.ToString()); // if needed
                    }
                }
                if (!string.IsNullOrEmpty(txtPassword.Text.Trim()))
                {
                    ShowMessage("User successfully added!", true);
                }
                else
                {
                    ShowMessage("User successfully added! (initial password auto-generated)", true);
                }

                // Clear input fields
                txtUsername.Text = string.Empty;
                txtUserFullName.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtPhoneNumber.Text = string.Empty;

                BindGrid(); // Refresh the grid with the new user
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding user: " + ex.Message, false);
            }
        }

        // --- UPDATE: Edit Mode triggers ---
        protected void gvUsers_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvUsers.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvUsers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvUsers.EditIndex = -1; // Exit edit mode
            BindGrid();
        }

        // --- UPDATE: Save changes to the database ---
        protected void gvUsers_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvUsers.Rows[e.RowIndex];
                string userId = gvUsers.DataKeys[e.RowIndex].Value.ToString();

                // Extract updated values from TextBoxes in the GridView
                string firstName = (row.Cells[1].Controls[0] as TextBox).Text;
                string lastName = (row.Cells[2].Controls[0] as TextBox).Text;
                string email = (row.Cells[3].Controls[0] as TextBox).Text;
                string phone = (row.Cells[4].Controls[0] as TextBox).Text;

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "UPDATE USERS SET USERNAME = :uname, USER_FULL_NAME = :ufullname, USER_EMAIL = :email, USER_PHONE = :phone WHERE USER_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("uname", firstName));
                        cmd.Parameters.Add(new OracleParameter("ufullname", lastName));
                        cmd.Parameters.Add(new OracleParameter("email", email));
                        cmd.Parameters.Add(new OracleParameter("phone", phone));
                        cmd.Parameters.Add(new OracleParameter("id", userId));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                gvUsers.EditIndex = -1; // Exit edit mode
                BindGrid();
                ShowMessage("User successfully updated!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating user: " + ex.Message, false);
            }
        }

        // --- DELETE: Remove user from database ---
        protected void gvUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string userId = gvUsers.DataKeys[e.RowIndex].Value.ToString();

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM USERS WHERE USER_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", userId));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                BindGrid();
                ShowMessage("User successfully deleted!", true);
            }
            catch (OracleException ex) when (ex.Number == 2292)
            {
                ShowMessage("Cannot delete this user because they have existing tickets.", false);
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting user: " + ex.Message, false);
            }
        }

        // Helper method to display colored success/error messages
        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "mt-3 d-block font-weight-bold text-success" : "mt-3 d-block font-weight-bold text-danger";
        }
    }
}
