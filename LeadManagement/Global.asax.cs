using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using log4net;
using log4net.Config;
using System.Web.Caching;

namespace Gabriels.CRM.LeadManagement
{
    public class Global : HttpApplication
    {

        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            GlobalContext.Properties["CRM_LogPath"] = Server.MapPath("~");
            XmlConfigurator.Configure();
            DbHelperSQL.ConnectionString = BaseConfiguration.CRMConnectionString;
            //updating static variable first time and adding cache item 
            string version = LeadManagementHelper.GetEnvironmentVariable("ApplicationResourceVersion");
            //CacheItemRemovedCallback onVersionRemoveCallback = new System.Web.Caching.CacheItemRemovedCallback(LeadManagementHelper.OnVersionRemove);

            System.Web.Caching.Cache cacheObject = System.Web.HttpContext.Current.Cache;
            cacheObject.Insert("Version", version, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);

            LeadManagementHelper.CustomTemplateCollection = LeadManagementHelper.GetCustomTemplates(Server.MapPath("~/includes/templates/custom/"));
            LeadManagementHelper.FileServiceUrl = HttpContext.Current.IsDebuggingEnabled ? "http://localhost:9411" : LeadManagementHelper.GetEnvironmentVariable("FileServiceUrl");
            LeadManagementHelper.ChartingServiceUrl = LeadManagementHelper.GetEnvironmentVariable("ChartingServiceUrl");
            LeadManagementHelper.EmailServiceUrl = LeadManagementHelper.GetEnvironmentVariable("EmailServiceUrl");
            LeadManagementHelper.XcelerateConnectUrl = LeadManagementHelper.GetEnvironmentVariable("XcelerateConnectUrl");
            LeadManagementHelper.AdminV4SSOUrl = LeadManagementHelper.GetEnvironmentVariable("AdminV4SSOUrl");
            LeadManagementHelper.IsDebugEnabled = HttpContext.Current.IsDebuggingEnabled;
            try
            {

                LeadManagementHelper.GoogleSyncConfiguration =
                    (GoogleSyncConfiguration)LeadManagementHelper.Deserialize(LeadManagementHelper.GetEnvironmentVariable("GoogleSyncConfiguration"),
                                                                               typeof(GoogleSyncConfiguration));
            }
            catch (Exception ex)
            {
                LeadManagementHelper.GoogleSyncConfiguration = null;
                ExceptionLogger.LogException(new CRMException("GoogleSyncConfiguration Deserialization error", ex));
            }

            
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
