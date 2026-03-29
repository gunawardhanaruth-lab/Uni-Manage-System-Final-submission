using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Unimanage_System_2
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Specific route for the Root (Home Page) to ensure it hits Account/Login
            routes.MapRoute(
                name: "Root",
                url: "",
                defaults: new { controller = "Account", action = "Login" }
            );

            // General route for everything else where we want action=Index as default
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
