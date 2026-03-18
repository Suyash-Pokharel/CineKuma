using System;
using System.Data;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration; // Needed for ConfigurationManager

namespace CineKuma
{
    public partial class Theaters : System.Web.UI.Page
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

        // --- READ: Fetch data and bind to GridView ---
        private void BindGrid()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    // Load theater records from THEATERS table (THEATER_CITY, THEATER_ADDRESS)
                    string query = "SELECT THEATER_ID, THEATER_NAME, THEATER_CITY, THEATER_ADDRESS FROM THEATERS ORDER BY THEATER_ID";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            gvTheaters.DataSource = dt;
                            gvTheaters.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading data: " + ex.Message, false);
            }
        }

        // --- CREATE: Insert a new record ---
        protected void btnAddTheater_Click(object sender, EventArgs e)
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

                    // Ensure sequence exists; if not, create starting after current max THEATER_ID
                    try
                    {
                        using (OracleCommand chk = new OracleCommand("SELECT COUNT(*) FROM USER_SEQUENCES WHERE SEQUENCE_NAME='THEATERS_SEQ'", con))
                        {
                            int seqExists = Convert.ToInt32(chk.ExecuteScalar());
                            if (seqExists == 0)
                            {
                                int maxId = Convert.ToInt32(new OracleCommand("SELECT NVL(MAX(TO_NUMBER(THEATER_ID)),0) FROM THEATERS", con).ExecuteScalar());
                                string createSeq = $"CREATE SEQUENCE THEATERS_SEQ START WITH {maxId + 1} INCREMENT BY 1 NOCACHE";
                                using (OracleCommand cseq = new OracleCommand(createSeq, con)) { cseq.ExecuteNonQuery(); }
                            }
                        }
                    }
                    catch (Exception) { /* ignore sequence creation errors */ }

                    string query = "INSERT INTO THEATERS (THEATER_ID, THEATER_NAME, THEATER_CITY, THEATER_ADDRESS) VALUES (THEATERS_SEQ.NEXTVAL, :name, :city, :address)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("name", txtTheaterName.Text));
                        cmd.Parameters.Add(new OracleParameter("city", txtCity.Text));
                        cmd.Parameters.Add(new OracleParameter("address", txtHallName.Text));

                        cmd.ExecuteNonQuery();
                    }
                }
                ShowMessage("Theater successfully added!", true);

                // Clear the input fields
                txtTheaterName.Text = "";
                txtCity.Text = "";
                txtHallName.Text = "";

                BindGrid(); // Refresh the grid
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding theater: " + ex.Message, false);
            }
        }

        // --- UPDATE: Edit Mode triggers ---
        protected void gvTheaters_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTheaters.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvTheaters_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTheaters.EditIndex = -1; // Exit edit mode
            BindGrid();
        }

        // --- UPDATE: Save changes to the database ---
        protected void gvTheaters_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvTheaters.Rows[e.RowIndex];
                string theaterId = gvTheaters.DataKeys[e.RowIndex].Value.ToString();

                // Extracting updated text from the auto-generated TextBoxes in the GridView
                string name = (row.Cells[1].Controls[0] as TextBox).Text;
                string city = (row.Cells[2].Controls[0] as TextBox).Text;
                string address = (row.Cells[3].Controls[0] as TextBox).Text;

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "UPDATE THEATERS SET THEATER_NAME = :name, THEATER_CITY = :city, THEATER_ADDRESS = :address WHERE THEATER_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("name", name));
                        cmd.Parameters.Add(new OracleParameter("city", city));
                        cmd.Parameters.Add(new OracleParameter("address", address));
                        cmd.Parameters.Add(new OracleParameter("id", theaterId));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                gvTheaters.EditIndex = -1; // Exit edit mode
                BindGrid();
                ShowMessage("Theater successfully updated!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating theater: " + ex.Message, false);
            }
        }

        // --- DELETE: Remove record from database ---
        protected void gvTheaters_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string theaterId = gvTheaters.DataKeys[e.RowIndex].Value.ToString();

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM THEATERS WHERE THEATER_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", theaterId));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                BindGrid();
                ShowMessage("Theater successfully deleted!", true);
            }
            catch (OracleException ex) when (ex.Number == 2292)
            {
                ShowMessage("Cannot delete this theater because there are showtimes scheduled here.", false);
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting theater: " + ex.Message, false);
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
