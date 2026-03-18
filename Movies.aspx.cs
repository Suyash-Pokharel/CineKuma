using System;
using System.Data;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Globalization; // Needed for date conversion
using System.Configuration; // Needed for ConfigurationManager

namespace CineKuma
{
    public partial class Movies : System.Web.UI.Page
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

        // --- READ: Fetch movie data and bind to GridView ---
        private void BindGrid()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    // Update 'MOVIES' to match your exact Oracle table name if different
                    string query = "SELECT MOVIE_ID, MOVIE_TITLE, DURATION_MINUTES, LANGUAGE, GENRE, RELEASE_DATE FROM MOVIES ORDER BY MOVIE_ID";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            gvMovies.DataSource = dt;
                            gvMovies.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading movie data: " + ex.Message, false);
            }
        }

        // --- CREATE: Insert a new movie ---
        protected void btnAddMovie_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                if (!int.TryParse(txtDuration.Text, out int durationMinutes) || durationMinutes <= 0)
                {
                    ShowMessage("Duration must be a positive number of minutes.", false);
                    return;
                }

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();

                    // Ensure sequence exists; if not, create starting after current max MOVIE_ID
                    try
                    {
                        using (OracleCommand chk = new OracleCommand("SELECT COUNT(*) FROM USER_SEQUENCES WHERE SEQUENCE_NAME='MOVIES_SEQ'", con))
                        {
                            int seqExists = Convert.ToInt32(chk.ExecuteScalar());
                            if (seqExists == 0)
                            {
                                int maxId = Convert.ToInt32(new OracleCommand("SELECT NVL(MAX(TO_NUMBER(MOVIE_ID)),0) FROM MOVIES", con).ExecuteScalar());
                                string createSeq = $"CREATE SEQUENCE MOVIES_SEQ START WITH {maxId + 1} INCREMENT BY 1 NOCACHE";
                                using (OracleCommand cseq = new OracleCommand(createSeq, con)) { cseq.ExecuteNonQuery(); }
                            }
                        }
                    }
                    catch (Exception) { /* ignore sequence creation errors */ }

                    string query = "INSERT INTO MOVIES (MOVIE_ID, MOVIE_TITLE, DURATION_MINUTES, LANGUAGE, GENRE, RELEASE_DATE) VALUES (MOVIES_SEQ.NEXTVAL, :title, :duration, :lang, :genre, :releaseDate)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("title", txtMovieTitle.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter("duration", durationMinutes)); // numeric duration
                        cmd.Parameters.Add(new OracleParameter("lang", txtLanguage.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter("genre", txtGenre.Text.Trim()));
                        // Convert the date from the TextBox to a DateTime object for Oracle
                        cmd.Parameters.Add(new OracleParameter("releaseDate", Convert.ToDateTime(txtReleaseDate.Text)));

                        cmd.ExecuteNonQuery();
                    }
                }
                ShowMessage("Movie successfully added!", true);

                // Clear input fields
                txtMovieTitle.Text = string.Empty;
                txtDuration.Text = string.Empty;
                txtLanguage.Text = string.Empty;
                txtGenre.Text = string.Empty;
                txtReleaseDate.Text = string.Empty;

                BindGrid(); // Refresh the grid
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding movie: " + ex.Message, false);
            }
        }

        // --- UPDATE: Edit Mode triggers ---
        protected void gvMovies_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvMovies.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvMovies_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvMovies.EditIndex = -1; // Exit edit mode
            BindGrid();
        }

        // --- UPDATE: Save changes to the database ---
        protected void gvMovies_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvMovies.Rows[e.RowIndex];
                string movieId = gvMovies.DataKeys[e.RowIndex].Value.ToString();

                string title = (row.Cells[1].Controls[0] as TextBox).Text;
                string duration = (row.Cells[2].Controls[0] as TextBox).Text;
                string language = (row.Cells[3].Controls[0] as TextBox).Text;
                string genre = (row.Cells[4].Controls[0] as TextBox).Text;
                string releaseDateStr = (row.Cells[5].Controls[0] as TextBox).Text;

                if (!int.TryParse(duration, out int durationMinutes) || durationMinutes <= 0)
                {
                    ShowMessage("Duration must be a positive number of minutes.", false);
                    return;
                }

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "UPDATE MOVIES SET MOVIE_TITLE = :title, DURATION_MINUTES = :duration, LANGUAGE = :lang, GENRE = :genre, RELEASE_DATE = :releaseDate WHERE MOVIE_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("title", title.Trim()));
                        cmd.Parameters.Add(new OracleParameter("duration", durationMinutes)); // numeric duration
                        cmd.Parameters.Add(new OracleParameter("lang", language.Trim()));
                        cmd.Parameters.Add(new OracleParameter("genre", genre.Trim()));
                        cmd.Parameters.Add(new OracleParameter("releaseDate", Convert.ToDateTime(releaseDateStr)));
                        cmd.Parameters.Add(new OracleParameter("id", movieId));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                gvMovies.EditIndex = -1;
                BindGrid();
                ShowMessage("Movie successfully updated!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating movie: " + ex.Message, false);
            }
        }

        // --- DELETE: Remove movie from database ---
        protected void gvMovies_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string movieId = gvMovies.DataKeys[e.RowIndex].Value.ToString();

                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM MOVIES WHERE MOVIE_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", movieId));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                BindGrid();
                ShowMessage("Movie successfully deleted!", true);
            }
            catch (OracleException ex) when (ex.Number == 2292)
            {
                ShowMessage("Cannot delete this movie because it is scheduled in a showtime.", false);
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting movie: " + ex.Message, false);
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "mt-3 d-block font-weight-bold text-success" : "mt-3 d-block font-weight-bold text-danger";
        }
    }
}
