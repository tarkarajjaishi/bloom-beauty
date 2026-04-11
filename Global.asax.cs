using System;
using System.Web;
using System.Web.Security;

namespace BloomBeauty
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            DatabaseInit.Initialize();
            DatabaseInit.MigrateDatabase();
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            if (HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated)
            {
                FormsIdentity identity = (FormsIdentity)HttpContext.Current.User.Identity;
                string role = identity.Ticket.UserData;
                HttpContext.Current.User = new System.Security.Principal.GenericPrincipal(identity, new string[] { role });
            }
        }
    }
}
