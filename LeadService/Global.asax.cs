using System;
using System.Collections.Generic;
using Autofac;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadService
{
    public class Global : System.Web.HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            //Debugger.Break();
            log4net.GlobalContext.Properties["CRM_LogPath"] = Server.MapPath("~");
            log4net.Config.XmlConfigurator.Configure();
            DbHelperSQL.ConnectionString = BaseConfiguration.CRMConnectionString;

			Container.Initialize(new List<Module> { new LeadServiceModule() });
		}

       
        void Application_End(object sender, EventArgs e)
        {
            //  Code that runs on application shutdown

        }

        void Application_Error(object sender, EventArgs e)
        {
            // Code that runs when an unhandled error occurs

        }

        void Session_Start(object sender, EventArgs e)
        {
            // Code that runs when a new session is started

        }

        void Session_End(object sender, EventArgs e)
        {
            // Code that runs when a session ends. 
            // Note: The Session_End event is raised only when the sessionstate mode
            // is set to InProc in the Web.config file. If session mode is set to StateServer 
            // or SQLServer, the event is not raised.

        }


    

    }
}
