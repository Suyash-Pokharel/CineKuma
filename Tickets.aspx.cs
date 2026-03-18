using System;
using System.Data;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration; // Needed for ConfigurationManager

namespace CineKuma
{
    public partial class Tickets : System.Web.UI.Page
    {
        // ⚠️ IMPORTANT: Connection string is now managed in Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateInsertDropdowns();
                BindGrid();
            }
        }

        // --- Helper: Fetch Data for DropDowns (supports optional parameters) ---
        private DataTable GetDropdownData(string query, params OracleParameter[] parameters)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // --- Populate the Create Form Dropdowns ---
        private void PopulateInsertDropdowns()
        {
            try
            {
                // Load Users (customer buying the ticket)
                ddlUsersInsert.DataSource = GetDropdownData("SELECT USER_ID, USERNAME || ' - ' || USER_FULL_NAME AS DISPLAY_TEXT FROM USERS ORDER BY USERNAME");
                ddlUsersInsert.DataTextField = "DISPLAY_TEXT";
                ddlUsersInsert.DataValueField = "USER_ID";
                ddlUsersInsert.DataBind();

                // Load Movies (for first dropdown)
                ddlMoviesInsert.DataSource = GetDropdownData("SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIES ORDER BY MOVIE_TITLE");
                ddlMoviesInsert.DataTextField = "MOVIE_TITLE";
                ddlMoviesInsert.DataValueField = "MOVIE_ID";
                ddlMoviesInsert.DataBind();

                PopulateTheatersForMovie();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading dropdowns: " + ex.Message, false);
            }
        }

        // --- Populate Theater/Hall dropdown based on selected movie ---
        private void PopulateTheatersForMovie()
        {
            ddlTheatersInsert.Items.Clear();
            ddlShowtimesInsert.Items.Clear();
            lblAvailableSeats.Text = string.Empty;
            txtPrice.Text = string.Empty;

            if (ddlMoviesInsert.Items.Count == 0) return;
            if (string.IsNullOrEmpty(ddlMoviesInsert.SelectedValue)) return;

            string query = @"SELECT DISTINCT H.HALL_ID,
                                       T.THEATER_NAME || ' - ' || H.HALL_NAME AS DISPLAY_TEXT
                                FROM SHOWTIMES S
                                INNER JOIN HALLS H ON S.HALL_ID = H.HALL_ID
                                INNER JOIN THEATERS T ON H.THEATER_ID = T.THEATER_ID
                                WHERE S.MOVIE_ID = :mid
                                ORDER BY DISPLAY_TEXT";

            ddlTheatersInsert.DataSource = GetDropdownData(query, new OracleParameter("mid", ddlMoviesInsert.SelectedValue));
            ddlTheatersInsert.DataTextField = "DISPLAY_TEXT";
            ddlTheatersInsert.DataValueField = "HALL_ID";
            ddlTheatersInsert.DataBind();

            // If this movie has no scheduled showtimes anywhere, there will be no theaters/halls
            if (ddlTheatersInsert.Items.Count == 0)
            {
                ShowMessage("No showtimes are scheduled for the selected movie yet. Please schedule it on the Showtimes page first.", false);
                return;
            }

            PopulateShowtimesForMovieAndHall();
        }

        // --- Populate Showtimes dropdown based on selected movie + hall ---
        private void PopulateShowtimesForMovieAndHall()
        {
            ddlShowtimesInsert.Items.Clear();
            lblAvailableSeats.Text = string.Empty;
            txtPrice.Text = string.Empty;
            ddlSeatRow.Items.Clear();
            ddlSeatColumn.Items.Clear();
            ddlSeatColumn.Enabled = false;

            if (ddlMoviesInsert.Items.Count == 0 || ddlTheatersInsert.Items.Count == 0) return;
            if (string.IsNullOrEmpty(ddlMoviesInsert.SelectedValue) || string.IsNullOrEmpty(ddlTheatersInsert.SelectedValue)) return;

            string query = @"SELECT SHOWTIME_ID,
                                     TO_CHAR(SHOW_DATETIME, 'YYYY-MM-DD HH24:MI') AS DISPLAY_TEXT
                              FROM SHOWTIMES
                              WHERE MOVIE_ID = :mid AND HALL_ID = :hid
                              ORDER BY SHOW_DATETIME";

            ddlShowtimesInsert.DataSource = GetDropdownData(query,
                new OracleParameter("mid", ddlMoviesInsert.SelectedValue),
                new OracleParameter("hid", ddlTheatersInsert.SelectedValue));
            ddlShowtimesInsert.DataTextField = "DISPLAY_TEXT";
            ddlShowtimesInsert.DataValueField = "SHOWTIME_ID";
            ddlShowtimesInsert.DataBind();

            // If there are no showtimes for this movie in the selected hall, inform the user
            if (ddlShowtimesInsert.Items.Count == 0)
            {
                ShowMessage("No showtimes found for this movie in the selected theater/hall.", false);
                return;
            }

            UpdateSeatsAndPrice();
        }

        // --- Compute available seats & default price for selected showtime ---
        private void UpdateSeatsAndPrice()
        {
            lblAvailableSeats.Text = string.Empty;

            if (ddlShowtimesInsert.Items.Count == 0 || string.IsNullOrEmpty(ddlShowtimesInsert.SelectedValue))
            {
                txtPrice.Text = string.Empty;
                return;
            }

            using (OracleConnection con = new OracleConnection(connStr))
            {
                  string query = @"SELECT H.HALL_CAPACITY,
                                  H.HALL_ID,
                                  S.BASE_PRICE,
                                  NVL((SELECT COUNT(*) FROM TICKETS T WHERE T.SHOWTIME_ID = S.SHOWTIME_ID), 0) AS SOLD
                              FROM SHOWTIMES S
                              INNER JOIN HALLS H ON S.HALL_ID = H.HALL_ID
                              WHERE S.SHOWTIME_ID = :sid";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(new OracleParameter("sid", ddlShowtimesInsert.SelectedValue));
                    con.Open();
                    using (OracleDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            int capacity = Convert.ToInt32(rdr["HALL_CAPACITY"]);
                            int hallId = Convert.ToInt32(rdr["HALL_ID"]);
                            int sold = Convert.ToInt32(rdr["SOLD"]);
                            int available = capacity - sold;
                            if (available < 0) available = 0;
                            lblAvailableSeats.Text = available.ToString();

                            decimal basePrice = Convert.ToDecimal(rdr["BASE_PRICE"]);
                            if (basePrice < 0) basePrice = 0;
                            txtPrice.Text = basePrice.ToString("F2");

                            // Populate seat rows for this hall and reset columns
                            PopulateSeatRows(hallId, Convert.ToInt32(ddlShowtimesInsert.SelectedValue));
                        }
                    }
                }
            }
        }

        // --- Populate available seat rows for the selected hall/showtime ---
        private void PopulateSeatRows(int hallId, int showtimeId)
        {
            ddlSeatRow.Items.Clear();
            ddlSeatColumn.Items.Clear();
            ddlSeatColumn.Enabled = false;

            using (OracleConnection con = new OracleConnection(connStr))
            {
                                string query = @"SELECT DISTINCT S.SEAT_ROW
                                                                 FROM SEATS S
                                                                 WHERE S.HALL_ID = :hid
                                                                     AND S.SEAT_ID NOT IN (SELECT SEAT_ID FROM TICKETS WHERE SHOWTIME_ID = :sid)
                                                                 ORDER BY S.SEAT_ROW";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                                        cmd.Parameters.Add(new OracleParameter("hid", hallId));
                                        cmd.Parameters.Add(new OracleParameter("sid", showtimeId));
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlSeatRow.DataSource = dt;
                        ddlSeatRow.DataTextField = "SEAT_ROW";
                        ddlSeatRow.DataValueField = "SEAT_ROW";
                        ddlSeatRow.DataBind();
                    }
                }
            }

            ddlSeatRow.Items.Insert(0, new ListItem("-- Select Row --", ""));
        }

        // --- Populate available seat columns for the selected row ---
        private void PopulateSeatColumnsForSelectedRow()
        {
            ddlSeatColumn.Items.Clear();
            ddlSeatColumn.Enabled = false;

            if (ddlShowtimesInsert.Items.Count == 0 || string.IsNullOrEmpty(ddlShowtimesInsert.SelectedValue))
                return;
            if (string.IsNullOrEmpty(ddlSeatRow.SelectedValue))
                return;

            using (OracleConnection con = new OracleConnection(connStr))
            {
                                string query = @"SELECT S.SEAT_ID, S.SEAT_COLUMN
                                                                 FROM SEATS S
                                                                 WHERE S.HALL_ID = (SELECT HALL_ID FROM SHOWTIMES WHERE SHOWTIME_ID = :sid1)
                                                                     AND S.SEAT_ROW = :seatRow
                                                                     AND S.SEAT_ID NOT IN (SELECT SEAT_ID FROM TICKETS WHERE SHOWTIME_ID = :sid2)
                                                                 ORDER BY TO_NUMBER(S.SEAT_COLUMN)";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                                        cmd.Parameters.Add(new OracleParameter("sid1", ddlShowtimesInsert.SelectedValue));
                                        cmd.Parameters.Add(new OracleParameter("seatRow", ddlSeatRow.SelectedValue));
                                        cmd.Parameters.Add(new OracleParameter("sid2", ddlShowtimesInsert.SelectedValue));
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlSeatColumn.DataSource = dt;
                        ddlSeatColumn.DataTextField = "SEAT_COLUMN";
                        ddlSeatColumn.DataValueField = "SEAT_ID";
                        ddlSeatColumn.DataBind();
                    }
                }
            }

            if (ddlSeatColumn.Items.Count == 0)
            {
                ShowMessage("No available seats in the selected row.", false);
                return;
            }

            ddlSeatColumn.Items.Insert(0, new ListItem("-- Select Column --", ""));
            ddlSeatColumn.Enabled = true;
        }

        // --- READ: Fetch ticket data ---
        private void BindGrid()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    // Join USERS so we can display friendly user text, but still keep USER_ID for editing
                    string query = @"SELECT T.TICKET_ID,
                                             T.BOOKING_ID AS USER_ID,
                                             U.USERNAME || ' - ' || U.USER_FULL_NAME AS USER_DISPLAY,
                                             T.SHOWTIME_ID,
                                             T.SEAT_ID AS SEAT_NUMBER,
                                             T.PRICE_PAID AS PRICE
                                      FROM TICKETS T
                                      INNER JOIN USERS U ON T.BOOKING_ID = U.USER_ID
                                      ORDER BY T.TICKET_ID DESC";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            gvTickets.DataSource = dt;
                            gvTickets.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading grid data: " + ex.Message, false);
            }
        }

        // --- CREATE: Insert a new ticket ---
        protected void btnAddTicket_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                if (string.IsNullOrEmpty(ddlSeatRow.SelectedValue) || string.IsNullOrEmpty(ddlSeatColumn.SelectedValue))
                {
                    ShowMessage("Please select a seat row and column.", false);
                    return;
                }

                if (!int.TryParse(ddlSeatColumn.SelectedValue, out int seatId) || seatId <= 0)
                {
                    ShowMessage("Please select a valid seat.", false);
                    return;
                }

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();

                    // Ensure sequence exists; if not, create starting after current max TICKET_ID
                    try
                    {
                        using (OracleCommand chk = new OracleCommand("SELECT COUNT(*) FROM USER_SEQUENCES WHERE SEQUENCE_NAME='TICKETS_SEQ'", con))
                        {
                            int seqExists = Convert.ToInt32(chk.ExecuteScalar());
                            if (seqExists == 0)
                            {
                                int maxId = Convert.ToInt32(new OracleCommand("SELECT NVL(MAX(TO_NUMBER(TICKET_ID)),0) FROM TICKETS", con).ExecuteScalar());
                                string createSeq = $"CREATE SEQUENCE TICKETS_SEQ START WITH {maxId + 1} INCREMENT BY 1 NOCACHE";
                                using (OracleCommand cseq = new OracleCommand(createSeq, con)) { cseq.ExecuteNonQuery(); }
                            }
                        }
                    }
                    catch (Exception) { /* ignore sequence creation errors */ }

                    // Always use the BASE_PRICE from SHOWTIMES for this showtime
                    decimal basePrice = 0m;
                    using (OracleCommand priceCmd = new OracleCommand("SELECT BASE_PRICE FROM SHOWTIMES WHERE SHOWTIME_ID = :sid", con))
                    {
                        priceCmd.Parameters.Add(new OracleParameter("sid", ddlShowtimesInsert.SelectedValue));
                        object result = priceCmd.ExecuteScalar();
                        if (result == null || result == DBNull.Value)
                        {
                            ShowMessage("Unable to determine ticket price for the selected showtime.", false);
                            return;
                        }
                        basePrice = Convert.ToDecimal(result);
                        if (basePrice < 0) basePrice = 0;
                    }

                    // Insert into actual TICKETS columns; set status/time here
                    string query = "INSERT INTO TICKETS (TICKET_ID, TICKET_STATUS, TICKET_TIME, PRICE_PAID, SEAT_ID, BOOKING_ID, SHOWTIME_ID) " +
                                   "VALUES (TICKETS_SEQ.NEXTVAL, 'CONFIRMED', SYSDATE, :price, :seat, :userId, :showtimeId)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("price", basePrice));
                        cmd.Parameters.Add(new OracleParameter("seat", seatId));
                        cmd.Parameters.Add(new OracleParameter("userId", ddlUsersInsert.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter("showtimeId", ddlShowtimesInsert.SelectedValue));

                        cmd.ExecuteNonQuery();
                    }
                }
                ShowMessage("Ticket successfully added!", true);

                // Clear input fields
                txtPrice.Text = "";
                ddlSeatRow.Items.Clear();
                ddlSeatColumn.Items.Clear();
                ddlSeatColumn.Enabled = false;

                BindGrid();
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding ticket: " + ex.Message, false);
            }
        }

        // --- UPDATE: Edit Mode setup (Triggered when user clicks 'Edit') ---
        protected void gvTickets_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTickets.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvTickets_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTickets.EditIndex = -1;
            BindGrid();
        }

        // --- UPDATE: Populate dropdowns inside the GridView when in Edit Mode ---
        protected void gvTickets_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                // Find controls inside the TemplateField
                DropDownList ddlUsersEdit = (DropDownList)e.Row.FindControl("ddlUsersEdit");
                DropDownList ddlShowtimesEdit = (DropDownList)e.Row.FindControl("ddlShowtimesEdit");
                HiddenField hdnUserId = (HiddenField)e.Row.FindControl("hdnUserId");
                HiddenField hdnShowtimeId = (HiddenField)e.Row.FindControl("hdnShowtimeId");

                // Bind User Dropdown (show username + full name)
                ddlUsersEdit.DataSource = GetDropdownData("SELECT USER_ID, USERNAME || ' - ' || USER_FULL_NAME AS DISPLAY_TEXT FROM USERS");
                ddlUsersEdit.DataTextField = "DISPLAY_TEXT";
                ddlUsersEdit.DataValueField = "USER_ID";
                ddlUsersEdit.DataBind();
                ddlUsersEdit.SelectedValue = hdnUserId.Value; // Set to current value

                // Bind Showtime Dropdown
                ddlShowtimesEdit.DataSource = GetDropdownData("SELECT SHOWTIME_ID, SHOWTIME_ID || ' - Show' AS DISPLAY_TEXT FROM SHOWTIMES");
                ddlShowtimesEdit.DataTextField = "DISPLAY_TEXT";
                ddlShowtimesEdit.DataValueField = "SHOWTIME_ID";
                ddlShowtimesEdit.DataBind();
                ddlShowtimesEdit.SelectedValue = hdnShowtimeId.Value; // Set to current value
            }
        }

        // --- UPDATE: Save changes ---
        protected void gvTickets_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvTickets.Rows[e.RowIndex];
                string ticketId = gvTickets.DataKeys[e.RowIndex].Value.ToString();

                // Extract updated values from controls
                DropDownList ddlUsersEdit = (DropDownList)row.FindControl("ddlUsersEdit");
                DropDownList ddlShowtimesEdit = (DropDownList)row.FindControl("ddlShowtimesEdit");
                string seatText = (row.Cells[3].Controls[0] as TextBox).Text;

                if (!int.TryParse(seatText, out int seatNumber) || seatNumber <= 0)
                {
                    ShowMessage("Seat ID must be a positive number.", false);
                    return;
                }

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    // Update BOOKING_ID, SHOWTIME_ID and SEAT_ID; PRICE_PAID follows the showtime's BASE_PRICE
                    string query = @"UPDATE TICKETS
                                      SET BOOKING_ID = :userId,
                                          SHOWTIME_ID = :showtimeId,
                                          SEAT_ID = :seat,
                                          PRICE_PAID = (SELECT BASE_PRICE FROM SHOWTIMES WHERE SHOWTIME_ID = :showtimeId)
                                      WHERE TICKET_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("userId", ddlUsersEdit.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter("showtimeId", ddlShowtimesEdit.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter("seat", seatNumber));
                        cmd.Parameters.Add(new OracleParameter("id", ticketId));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                gvTickets.EditIndex = -1;
                BindGrid();
                ShowMessage("Ticket successfully updated!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating ticket: " + ex.Message, false);
            }
        }

        // --- DELETE: Remove ticket ---
        protected void gvTickets_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string ticketId = gvTickets.DataKeys[e.RowIndex].Value.ToString();

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM TICKETS WHERE TICKET_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", ticketId));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                BindGrid();
                ShowMessage("Ticket successfully deleted!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting ticket: " + ex.Message, false);
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "mt-3 d-block font-weight-bold text-success" : "mt-3 d-block font-weight-bold text-danger";
        }

        // --- Dropdown change handlers for cascading selections ---
        protected void ddlMoviesInsert_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateTheatersForMovie();
        }

        protected void ddlTheatersInsert_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateShowtimesForMovieAndHall();
        }

        protected void ddlShowtimesInsert_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSeatsAndPrice();
        }

        protected void ddlSeatRow_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateSeatColumnsForSelectedRow();
        }
    }
}
