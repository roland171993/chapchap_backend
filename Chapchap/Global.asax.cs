using System;
using System.Diagnostics;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Chapchap.Presenters;
using Chapchap.Utils;

namespace Chapchap
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        private const string TAG = "WebApiApplication";

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            
            
            AppDomain.CurrentDomain.UnhandledException += (sender, eventArgs) =>
            {
                Debug.WriteLine(eventArgs.ExceptionObject.ToString());
                Uti.NotifyLog(TAG,"Application_Start",0, eventArgs.ExceptionObject.ToString());
            };
            
            // Ini All DB Connection
            var dbManager = new AppManager();
            dbManager.Ini();
            // Ini SocketConnection
            SocketManager.GetInstance.Ini();
        }

        public override void Dispose()
        {
            base.Dispose();
            NoSQLInjectionManager.OnDestroy();
            SocketManager.GetInstance.OnDestroyOrUnMount();
        }
    }
}
