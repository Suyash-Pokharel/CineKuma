using System;
using System.Data;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration; // Needed for ConfigurationManager

namespace CineKuma
{
    public partial class Showtimes : System.Web.UI.Page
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

        private DataTable GetDropdownData(string query)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                using (OracleDataAdapter sda = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    return dt;
                }
            }
        }

        private void PopulateInsertDropdowns()
        {
            try
            {
                // Load Movies
                ddlMoviesInsert.DataSource = GetDropdownData("SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIES ORDER BY MOVIE_TITLE");
                ddlMoviesInsert.DataTextField = "MOVIE_TITLE";
                ddlMoviesInsert.DataValueField = "MOVIE_ID";
                ddlMoviesInsert.DataBind();

                // Load Halls (show theater + hall name)
                ddlTheatersInsert.DataSource = GetDropdownData("SELECT H.HALL_ID, T.THEATER_NAME || ' - ' || H.HALL_NAME AS NAME FROM HALLS H INNER JOIN THEATERS T ON H.THEATER_ID = T.THEATER_ID ORDER BY T.THEATER_NAME, H.HALL_NAME");
                ddlTheatersInsert.DataTextField = "NAME";
                ddlTheatersInsert.DataValueField = "HALL_ID";
                ddlTheatersInsert.DataBind();
            }
            catch (Exception ex) { ShowMessage("Error loading dropdowns: " + ex.Message, false); }
        }

        private void BindGrid()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = @"SELECT SHOWTIME_ID,
                                            MOVIE_ID,
                                            HALL_ID AS THEATER_ID,
                                            TRUNC(SHOW_DATETIME) AS SHOW_DATE,
                                            TO_CHAR(SHOW_DATETIME, 'HH24:MI') AS START_TIME,
                                            BASE_PRICE
                                     FROM SHOWTIMES
                                     ORDER BY SHOW_DATETIME DESC";
                    using (OracleDataAdapter sda = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        gvShowtimes.DataSource = dt;
                        gvShowtimes.DataBind();
                    }
                }
            }
            catch (Exception ex) { ShowMessage("Error loading grid: " + ex.Message, false); }
        }

        protected void btnAddShowtime_Click(object sender, EventArgs e)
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

                    if (!decimal.TryParse(txtBasePrice.Text, out decimal basePrice) || basePrice < 0)
                    {
                        ShowMessage("Base Price must be zero or greater.", false);
                        return;
                    }

                    // Ensure sequence exists; if not, create starting after current max SHOWTIME_ID
                    try
                    {
                        using (OracleCommand chk = new OracleCommand("SELECT COUNT(*) FROM USER_SEQUENCES WHERE SEQUENCE_NAME='SHOWTIMES_SEQ'", con))
                        {
                            int seqExists = Convert.ToInt32(chk.ExecuteScalar());
                            if (seqExists == 0)
                            {
                                int maxId = Convert.ToInt32(new OracleCommand("SELECT NVL(MAX(TO_NUMBER(SHOWTIME_ID)),0) FROM SHOWTIMES", con).ExecuteScalar());
                                string createSeq = $"CREATE SEQUENCE SHOWTIMES_SEQ START WITH {maxId + 1} INCREMENT BY 1 NOCACHE";
                                using (OracleCommand cseq = new OracleCommand(createSeq, con)) { cseq.ExecuteNonQuery(); }
                            }
                        }
                    }
                    catch (Exception) { /* ignore sequence creation errors */ }

                    string query = "INSERT INTO SHOWTIMES (SHOWTIME_ID, MOVIE_ID, HALL_ID, SHOW_DATETIME, BASE_PRICE) VALUES (SHOWTIMES_SEQ.NEXTVAL, :mid, :hid, :sdatetime, :bprice)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        DateTime showDate = Convert.ToDateTime(txtShowDate.Text);
                        TimeSpan showTime = TimeSpan.Parse(txtStartTime.Text);
                        DateTime showDateTime = showDate.Date + showTime;

                        cmd.Parameters.Add(new OracleParameter("mid", ddlMoviesInsert.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter("hid", ddlTheatersInsert.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter("sdatetime", showDateTime));
                        cmd.Parameters.Add(new OracleParameter("bprice", basePrice));
                        cmd.ExecuteNonQuery();
                    }
                }
                ShowMessage("Showtime scheduled successfully!", true);
                BindGrid();
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message, false); }
        }

        protected void gvShowtimes_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvShowtimes.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvShowtimes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvShowtimes.EditIndex = -1;
            BindGrid();
        }

        protected void gvShowtimes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                DropDownList ddlMoviesEdit = (DropDownList)e.Row.FindControl("ddlMoviesEdit");
                DropDownList ddlTheatersEdit = (DropDownList)e.Row.FindControl("ddlTheatersEdit");

                ddlMoviesEdit.DataSource = GetDropdownData("SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIES");
                ddlMoviesEdit.DataTextField = "MOVIE_TITLE";
                ddlMoviesEdit.DataValueField = "MOVIE_ID";
                ddlMoviesEdit.DataBind();
                ddlMoviesEdit.SelectedValue = ((HiddenField)e.Row.FindControl("hdnMovieId")).Value;

                ddlTheatersEdit.DataSource = GetDropdownData("SELECT H.HALL_ID, T.THEATER_NAME || ' - ' || H.HALL_NAME AS NAME FROM HALLS H INNER JOIN THEATERS T ON H.THEATER_ID = T.THEATER_ID ORDER BY T.THEATER_NAME, H.HALL_NAME");
                ddlTheatersEdit.DataTextField = "NAME";
                ddlTheatersEdit.DataValueField = "HALL_ID";
                ddlTheatersEdit.DataBind();
                ddlTheatersEdit.SelectedValue = ((HiddenField)e.Row.FindControl("hdnTheaterId")).Value;
            }
        }

        protected void gvShowtimes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvShowtimes.Rows[e.RowIndex];
                string id = gvShowtimes.DataKeys[e.RowIndex].Value.ToString();
                string mid = ((DropDownList)row.FindControl("ddlMoviesEdit")).SelectedValue;
                string tid = ((DropDownList)row.FindControl("ddlTheatersEdit")).SelectedValue;
                string sdate = (row.Cells[3].Controls[0] as TextBox).Text;
                string stime = (row.Cells[4].Controls[0] as TextBox).Text;
                string bpriceText = (row.Cells[5].Controls[0] as TextBox).Text;

                if (!decimal.TryParse(bpriceText, out decimal basePrice) || basePrice < 0)
                {
                    ShowMessage("Base Price must be zero or greater.", false);
                    return;
                }

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    DateTime showDate = Convert.ToDateTime(sdate);
                    TimeSpan showTime = TimeSpan.Parse(stime);
                    DateTime showDateTime = showDate.Date + showTime;

                    string query = "UPDATE SHOWTIMES SET MOVIE_ID=:mid, HALL_ID=:hid, SHOW_DATETIME=:sdatetime, BASE_PRICE=:bprice WHERE SHOWTIME_ID=:id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("mid", mid));
                        cmd.Parameters.Add(new OracleParameter("hid", tid));
                        cmd.Parameters.Add(new OracleParameter("sdatetime", showDateTime));
                        cmd.Parameters.Add(new OracleParameter("bprice", basePrice));
                        cmd.Parameters.Add(new OracleParameter("id", id));
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                gvShowtimes.EditIndex = -1;
                BindGrid();
                ShowMessage("Update successful!", true);
            }
            catch (Exception ex) { ShowMessage("Update error: " + ex.Message, false); }
        }

        protected void gvShowtimes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string id = gvShowtimes.DataKeys[e.RowIndex].Value.ToString();
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    using (OracleCommand cmd = new OracleCommand("DELETE FROM SHOWTIMES WHERE SHOWTIME_ID=:id", con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", id));
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                BindGrid();
                ShowMessage("Deleted successfully!", true);
            }
            catch (OracleException ex) when (ex.Number == 2292)
            {
                ShowMessage("Cannot delete this showtime because tickets have been sold for it.", false);
            }
            catch (Exception ex) { ShowMessage("Delete error: " + ex.Message, false); }
        }

        private void ShowMessage(string msg, bool success)
        {
            lblMessage.Text = msg;
            lblMessage.CssClass = success ? "text-success" : "text-danger";
        }
    }
}
