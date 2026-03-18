using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CineKuma
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Reliable detection via Request.Path
                string path = Request.Path ?? string.Empty;
                string lowerPath = path.ToLowerInvariant();
                bool hide = lowerPath.Contains("/login") || lowerPath.Contains("/register");

                // Hide navbar and footer on login/register pages
                if (navBar != null) navBar.Visible = !hide;
                if (footerBar != null) footerBar.Visible = !hide;

                // Add or remove the 'auth-page' class on the main container reliably
                // Force a stable class list for the main container on every request
                // so login/register pages always use the narrower auth layout.
                try
                {
                    if (mainContainer != null)
                    {
                        if (hide)
                        {
                            // Auth pages: full-page flex container that centers the auth card
                            mainContainer.Attributes["class"] = "auth-page-container";
                        }
                        else
                        {
                            // Normal pages: Bootstrap container with standard white content box
                            mainContainer.Attributes["class"] = "container main-container";
                        }
                    }
                }
                catch { }
            }
            catch { }
        }
    }
}