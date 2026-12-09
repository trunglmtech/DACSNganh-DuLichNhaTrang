using System.Web.Mvc;
using System.Web.Routing;

namespace NhaTrangTravel
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "AdminPlaces",
                url: "Admin/Places/{action}/{id}",
                defaults: new { controller = "AdminPlaces", action = "Index", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "AdminCategories",
                url: "Admin/Categories/{action}/{id}",
                defaults: new { controller = "AdminCategories", action = "Index", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
