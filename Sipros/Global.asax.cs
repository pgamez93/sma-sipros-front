using System;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Optimization;

namespace Sipros
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            MvcHandler.DisableMvcResponseHeader = true;
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            Bootstrapper.Initialise();
        }

        protected void Application_PreSendRequestHeaders(object source, EventArgs e)
        {
            Response.Headers.Remove("Server");
        }
    }
}