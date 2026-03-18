using System;
using System.Data;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration; // Needed for ConfigurationManager

namespace CineKuma
{
    public partial class TheaterMovieSchedule : System.Web.UI.Page
    {
        // ⚠️ IMPORTANT: Connection string is now managed in Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateTheaters();
                // Optional: Load the schedule for the first theater by default
                if (ddlTheaters.Items.Count > 0)
                {
                    BindSchedule(ddlTheaters.SelectedValue);
                }
            }
        }

        // --- Step 1: Load the DropDown with Theater Names ---
        private void PopulateTheaters()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    // Selecting Theater Name and City to help the user identify the location
                    string query = "SELECT THEATER_ID, THEATER_NAME || ' - ' || THEATER_CITY AS DISPLAY_NAME FROM THEATERS ORDER BY THEATER_NAME";
                    using (OracleDataAdapter sda = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        ddlTheaters.DataSource = dt;
                        ddlTheaters.DataTextField = "DISPLAY_NAME";
                        ddlTheaters.DataValueField = "THEATER_ID";
                        ddlTheaters.DataBind();

                        // Add a default "Select" option
                        ddlTheaters.Items.Insert(0, new ListItem("-- Select Theater --", "0"));
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("Error loading theaters: " + ex.Message);
            }
        }

        // --- Step 2: Triggered when user selects a different theater ---
        protected void ddlTheaters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTheaters.SelectedValue != "0")
            {
                BindSchedule(ddlTheaters.SelectedValue);
            }
            else
            {
                gvSchedule.DataSource = null;
                gvSchedule.DataBind();
            }
        }

        // --- Step 3: FETCH THE DATA (The Complex SQL JOIN) ---
        private void BindSchedule(string theaterId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    /* 
                       COMPLEX QUERY EXPLANATION:
                       We select data from SHOWTIMES (S) and JOIN it with MOVIES (M) 
                       using the MOVIE_ID foreign key.
                    */
                    string query = @"SELECT M.MOVIE_TITLE,
                                           M.LANGUAGE,
                                           M.GENRE,
                                           TRUNC(S.SHOW_DATETIME) AS SHOW_DATE,
                                           TO_CHAR(S.SHOW_DATETIME, 'HH24:MI') AS START_TIME
                                    FROM SHOWTIMES S 
                                    INNER JOIN MOVIES M ON S.MOVIE_ID = M.MOVIE_ID 
                                    WHERE S.HALL_ID = :hid 
                                    ORDER BY S.SHOW_DATETIME";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("hid", theaterId));
                        using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            sda.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                lblNoData.Visible = false;
                                gvSchedule.DataSource = dt;
                                gvSchedule.DataBind();
                            }
                            else
                            {
                                lblNoData.Visible = true;
                                gvSchedule.DataSource = null;
                                gvSchedule.DataBind();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("Error loading schedule: " + ex.Message);
            }
        }
    }
}
