using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Microsoft.AspNet.FriendlyUrls;

namespace SistemaInventario
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            var settings = new FriendlyUrlSettings();
            settings.AutoRedirectMode = RedirectMode.Permanent;
            routes.EnableFriendlyUrls(settings);

            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                    name: "Default",
                    url: "{controller}/{action}/{id}",
                    defaults: new { action = "Index", id = UrlParameter.Optional }
                );

            routes.MapRoute(
                "Productos",
                "Productos",
                "~/Views/Productos/Index.aspx"
            );

            routes.MapRoute(
                "Categorias",
                "Categorias",
                "~/Views/Categorias/Index.aspx"
            );
            
            routes.MapRoute(
               "Reporte",
               "Reporte",
               "~/Views/Report/Index.aspx"
           );
        }
    }
}
