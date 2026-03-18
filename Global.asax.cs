using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.IO;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace CineKuma
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            try
            {
                // Code that runs on application startup
                RouteConfig.RegisterRoutes(RouteTable.Routes);
                BundleConfig.RegisterBundles(BundleTable.Bundles);
            }
            catch (Exception ex)
            {
                try
                {
                    string path = Server.MapPath("~/App_Data/startup_error.txt");
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, DateTime.Now.ToString("u") + "\r\n" + ex.ToString());
                }
                catch { }
                throw; // rethrow so IIS still surfaces the failure
            }
        }

        void Application_AcquireRequestState(object sender, EventArgs e)
        {
            try
            {
                var ctx = HttpContext.Current;
                if (ctx == null) return;

                string path = ctx.Request.Path ?? "/";
                string lower = path.ToLowerInvariant();

                // filename-safe check for login/register (handles virtual dirs)
                string[] parts = lower.Trim('/').Split('/');
                string file = parts.Length > 0 ? parts[parts.Length - 1] : string.Empty;
                if (file == "login" || file == "login.aspx" || file == "register" || file == "register.aspx") return;

                // Allow static resources and bundles (anywhere in path)
                if (lower.Contains("/content/") || lower.Contains("/scripts/") || lower.Contains("/bundles/") || lower.Contains("/favicon") || lower.Contains("/app_data/")) return;

                // Allow file requests (images, css, js, fonts, etc.) — skip if path contains a dot
                if (lower.IndexOf('.') >= 0) return;

                // If session exists and user is authenticated, allow
                if (ctx.Session != null && ctx.Session["UserId"] != null) return;

                // Not authenticated — redirect to Login page
                ctx.Response.Redirect("~/Login.aspx", true);
            }
            catch { /* don't throw from global error path */ }
        }
    }
}