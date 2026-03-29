using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Security.Principal;
using Unimanage_System_2.Models;
namespace Unimanage_System_2
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_PostAuthenticateRequest(Object sender, EventArgs e)
        {
            if (FormsAuthentication.CookiesSupported == true)
            {
                if (Request.Cookies[FormsAuthentication.FormsCookieName] != null)
                {
                    try
                    {
                        // Parse the Auth Ticket directly from RAM - ZERO Database calls!
                        var authTicket = FormsAuthentication.Decrypt(Request.Cookies[FormsAuthentication.FormsCookieName].Value);
                        
                        string email = authTicket.Name;
                        string role = !string.IsNullOrEmpty(authTicket.UserData) ? authTicket.UserData : "Student";

                        // Attach the Identity and Role to the running HTTP Context Request AND Thread
                        var identity = new GenericIdentity(email);
                        var principal = new GenericPrincipal(identity, new string[] { role });
                        HttpContext.Current.User = principal;
                        System.Threading.Thread.CurrentPrincipal = principal;
                    }
                    catch (Exception)
                    {
                        // If decryption or DB fails, let it fallback to unauthorized
                    }
                }
            }
        }
    }
}
