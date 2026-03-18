using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace CineKuma
{
    public partial class Halls : System.Web.UI.Page
    {
        // Connection string from Web.config
        private readonly string connStr = ConfigurationManager.ConnectionStrings["OracleDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheaters();
                BindGrid();
            }
        }

        private void LoadTheaters()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                using (OracleDataAdapter sda = new OracleDataAdapter("SELECT THEATER_ID, THEATER_NAME FROM THEATERS ORDER BY THEATER_NAME", con))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    ddlTheaters.DataSource = dt;
                    ddlTheaters.DataTextField = "THEATER_NAME";
                    ddlTheaters.DataValueField = "THEATER_ID";
                    ddlTheaters.DataBind();

                    ddlTheaters.Items.Insert(0, new ListItem("-- Select Theater --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading theaters: " + ex.Message, false);
            }
        }

        private void BindGrid()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                  using (OracleCommand cmd = new OracleCommand(@"SELECT H.HALL_ID,
                                                  T.THEATER_NAME,
                                                  H.HALL_NAME,
                                                  H.HALL_CAPACITY
                                              FROM HALLS H
                                              INNER JOIN THEATERS T ON H.THEATER_ID = T.THEATER_ID
                                              ORDER BY H.HALL_ID", con))
                using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    gvHalls.DataSource = dt;
                    gvHalls.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading halls: " + ex.Message, false);
            }
        }

        protected void btnAddHall_Click(object sender, EventArgs e)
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

                    int seatRows = Convert.ToInt32(txtSeatRows.Text);
                    int seatColumns = Convert.ToInt32(txtSeatColumns.Text);

                    // Limit rows to 26 (A-Z) so seat rows are single characters
                    if (seatRows < 1 || seatRows > 26 || seatColumns < 1)
                    {
                        ShowMessage("Seat rows must be between 1 and 26 and seat columns must be at least 1.", false);
                        return;
                    }

                    int hallCapacity = seatRows * seatColumns;

                    // Ensure HALLS_SEQ exists; if not, create it based on current max HALL_ID
                    try
                    {
                        using (OracleCommand chk = new OracleCommand("SELECT COUNT(*) FROM USER_SEQUENCES WHERE SEQUENCE_NAME='HALLS_SEQ'", con))
                        {
                            int seqExists = Convert.ToInt32(chk.ExecuteScalar());
                            if (seqExists == 0)
                            {
                                int maxId = Convert.ToInt32(new OracleCommand("SELECT NVL(MAX(HALL_ID),0) FROM HALLS", con).ExecuteScalar());
                                string createSeq = $"CREATE SEQUENCE HALLS_SEQ START WITH {maxId + 1} INCREMENT BY 1 NOCACHE";
                                using (OracleCommand cseq = new OracleCommand(createSeq, con))
                                {
                                    cseq.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // ignore sequence creation errors
                    }

                    string query = "INSERT INTO HALLS (HALL_ID, THEATER_ID, HALL_NAME, HALL_CAPACITY) VALUES (HALLS_SEQ.NEXTVAL, :theaterId, :name, :capacity)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("theaterId", ddlTheaters.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter("name", txtHallName.Text));
                        cmd.Parameters.Add(new OracleParameter("capacity", hallCapacity));
                        cmd.ExecuteNonQuery();
                    }

                    // Get the newly created HALL_ID from the sequence
                    int hallId;
                    using (OracleCommand getIdCmd = new OracleCommand("SELECT HALLS_SEQ.CURRVAL FROM DUAL", con))
                    {
                        hallId = Convert.ToInt32(getIdCmd.ExecuteScalar());
                    }

                    // Generate SEATS records for this hall
                    GenerateSeatsForHall(con, hallId, seatRows, seatColumns);
                }

                ShowMessage("Hall successfully added!", true);
                txtHallName.Text = string.Empty;
                txtSeatRows.Text = string.Empty;
                txtSeatColumns.Text = string.Empty;
                ddlTheaters.SelectedIndex = 0;
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding hall: " + ex.Message, false);
            }
        }

        // Generate SEATS for a hall based on the number of rows (A, B, C...) and columns (1, 2, 3...)
        private void GenerateSeatsForHall(OracleConnection con, int hallId, int seatRows, int seatColumns)
        {
            // Ensure SEATS_SEQ exists; if not, create it based on current max SEAT_ID
            try
            {
                using (OracleCommand chk = new OracleCommand("SELECT COUNT(*) FROM USER_SEQUENCES WHERE SEQUENCE_NAME='SEATS_SEQ'", con))
                {
                    int seqExists = Convert.ToInt32(chk.ExecuteScalar());
                    if (seqExists == 0)
                    {
                        int maxId = 0;
                        using (OracleCommand maxCmd = new OracleCommand("SELECT NVL(MAX(SEAT_ID),0) FROM SEATS", con))
                        {
                            maxId = Convert.ToInt32(maxCmd.ExecuteScalar());
                        }

                        string createSeq = $"CREATE SEQUENCE SEATS_SEQ START WITH {maxId + 1} INCREMENT BY 1 NOCACHE";
                        using (OracleCommand cseq = new OracleCommand(createSeq, con))
                        {
                            cseq.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Ignore sequence creation errors; assume it exists if creation fails
            }

            for (int r = 0; r < seatRows; r++)
            {
                char rowChar = (char)('A' + r);
                string seatRow = rowChar.ToString();

                for (int c = 1; c <= seatColumns; c++)
                {
                    string seatColumn = c.ToString();
                    string seatNumber = seatRow + seatColumn; // e.g., A1, B5

                    using (OracleCommand cmd = new OracleCommand("INSERT INTO SEATS (SEAT_ID, HALL_ID, SEAT_NUMBER, SEAT_ROW, SEAT_COLUMN) VALUES (SEATS_SEQ.NEXTVAL, :hallId, :seatNumber, :seatRow, :seatColumn)", con))
                    {
                        cmd.Parameters.Add(new OracleParameter("hallId", hallId));
                        cmd.Parameters.Add(new OracleParameter("seatNumber", seatNumber));
                        cmd.Parameters.Add(new OracleParameter("seatRow", seatRow));
                        cmd.Parameters.Add(new OracleParameter("seatColumn", seatColumn));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        protected void gvHalls_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvHalls.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvHalls_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvHalls.EditIndex = -1;
            BindGrid();
        }

        protected void gvHalls_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvHalls.Rows[e.RowIndex];
                string hallId = gvHalls.DataKeys[e.RowIndex].Value.ToString();

                string hallName = (row.Cells[2].Controls[0] as TextBox).Text;

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "UPDATE HALLS SET HALL_NAME = :name WHERE HALL_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("name", hallName));
                        cmd.Parameters.Add(new OracleParameter("id", hallId));
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                gvHalls.EditIndex = -1;
                BindGrid();
                ShowMessage("Hall successfully updated!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating hall: " + ex.Message, false);
            }
        }

        protected void gvHalls_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string hallId = gvHalls.DataKeys[e.RowIndex].Value.ToString();

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM HALLS WHERE HALL_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", hallId));
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                BindGrid();
                ShowMessage("Hall successfully deleted!", true);
            }
            catch (OracleException ex) when (ex.Number == 2292)
            {
                ShowMessage("Cannot delete this hall because there are showtimes scheduled in it.", false);
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting hall: " + ex.Message, false);
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess
                ? "mt-3 d-block font-weight-bold text-success"
                : "mt-3 d-block font-weight-bold text-danger";
        }
    }
}