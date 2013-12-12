using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.Xml;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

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
            BaseConfiguration.Sites = GetActiveWebsites();
            //Application["sites"] = GetActiveWebsites();
        }

        private string GetActiveWebsites()
        {
            string result = "";
            try
            {
                SqlDataReader dataReader = DbHelperSQL.ExecuteReader("usp_CRM_GetActiveIdWebsite");
                List<string> arr = new List<string>();
                while (dataReader.Read())
                {
                    arr.Add(dataReader["IdWebSite"].ToString());
                }
                result = "|" + String.Join("|", arr) + "|";
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Application Initialization GetActiveWebsites error", ex));
            }
            return result;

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
