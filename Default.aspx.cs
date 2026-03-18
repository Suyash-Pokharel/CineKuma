using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace CineKuma
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardData();
            }
        }

        // Connection string shared with other management pages
        private string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings["OracleDb"].ConnectionString; }
        }

        private void LoadDashboardData()
        {
            try
            {
                LoadCounts();
                LoadUpcomingShowtimes();
                LoadRecentTickets();
            }
            catch (Exception)
            {
                // Dashboard is read-only; avoid throwing visible errors here
            }
        }

        private void LoadCounts()
        {
            using (OracleConnection con = new OracleConnection(ConnStr))
            {
                con.Open();

                // All counts are totals over the entire table
                lblMovieCount.Text = ExecuteScalarCount(con, "SELECT COUNT(*) FROM MOVIES");
                lblUserCount.Text = ExecuteScalarCount(con, "SELECT COUNT(*) FROM USERS");
                lblTheaterCount.Text = ExecuteScalarCount(con, "SELECT COUNT(*) FROM THEATERS");
                lblHallCount.Text = ExecuteScalarCount(con, "SELECT COUNT(*) FROM HALLS");
                lblUpcomingShowtimes.Text = ExecuteScalarCount(con, "SELECT COUNT(*) FROM SHOWTIMES");
                lblTicketsToday.Text = ExecuteScalarCount(con, "SELECT COUNT(*) FROM TICKETS");
            }
        }

        private string ExecuteScalarCount(OracleConnection con, string sql)
        {
            using (OracleCommand cmd = new OracleCommand(sql, con))
            {
                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return "0";
                return Convert.ToInt32(result).ToString();
            }
        }

        private void LoadUpcomingShowtimes()
        {
            using (OracleConnection con = new OracleConnection(ConnStr))
            {
                string query = @"SELECT *
                                  FROM (
                                      SELECT M.MOVIE_TITLE,
                                             T.THEATER_NAME,
                                             H.HALL_NAME,
                                             TO_CHAR(S.SHOW_DATETIME, 'YYYY-MM-DD HH24:MI') AS SHOWTIME,
                                             S.BASE_PRICE
                                      FROM SHOWTIMES S
                                      INNER JOIN MOVIES M ON S.MOVIE_ID = M.MOVIE_ID
                                      INNER JOIN HALLS H ON S.HALL_ID = H.HALL_ID
                                      INNER JOIN THEATERS T ON H.THEATER_ID = T.THEATER_ID
                                      WHERE S.SHOW_DATETIME >= SYSDATE
                                      ORDER BY S.SHOW_DATETIME
                                  )
                                  WHERE ROWNUM <= 5";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvUpcomingShowtimes.DataSource = dt;
                    gvUpcomingShowtimes.DataBind();
                }
            }
        }

        private void LoadRecentTickets()
        {
            using (OracleConnection con = new OracleConnection(ConnStr))
            {
                string query = @"SELECT *
                                  FROM (
                                      SELECT T.TICKET_ID,
                                             U.USERNAME || ' - ' || U.USER_FULL_NAME AS USER_DISPLAY,
                                             M.MOVIE_TITLE,
                                             TO_CHAR(S.SHOW_DATETIME, 'YYYY-MM-DD HH24:MI') AS SHOWTIME,
                                             T.PRICE_PAID
                                      FROM TICKETS T
                                      INNER JOIN USERS U ON T.BOOKING_ID = U.USER_ID
                                      INNER JOIN SHOWTIMES S ON T.SHOWTIME_ID = S.SHOWTIME_ID
                                      INNER JOIN MOVIES M ON S.MOVIE_ID = M.MOVIE_ID
                                      ORDER BY T.TICKET_TIME DESC
                                  )
                                  WHERE ROWNUM <= 5";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvRecentTickets.DataSource = dt;
                    gvRecentTickets.DataBind();
                }
            }
        }
    }
}