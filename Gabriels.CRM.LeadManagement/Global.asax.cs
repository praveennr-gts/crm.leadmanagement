using Autofac;
using Autofac.Integration.Web;
using Gabriels.CRM.BusinessLayer.EnviromentVariables;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using LeadManagement;
using log4net;
using log4net.Config;
using System;
using System.Collections.Generic;
using System.IdentityModel.Services;
using System.Net;
using System.Security.Cryptography;
using System.Threading;
using System.Web;

// ReSharper disable once CheckNamespace
namespace Gabriels.CRM.LeadManagement
{
    public class Global : HttpApplication, IContainerProviderAccessor
    {
        private readonly IEnviromentVariablesBL _enviromentVariablesBL;

        public Global()
        {
            Container.Initialize(new List<Module> { new PresentationModule() });
            _enviromentVariablesBL = Container.Resolve<IEnviromentVariablesBL>();
        }

        void Application_Start(object sender, EventArgs e)
        {
            // set log4net variables
            XmlConfigurator.ConfigureAndWatch(new System.IO.FileInfo(Server.MapPath("~") + "log4net.config"));

            // define connection string
            DbHelperSQL.ConnectionString = BaseConfiguration.CRMConnectionString;

            // set resource version
            var version = _enviromentVariablesBL.GetEnvironmentVariableAsync("ApplicationResourceVersion").Result;
            // insert into cache
            HttpContext.Current.Cache.Insert("Version", version, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);

            // define helper values
            LeadManagementHelper.CustomTemplateCollection = LeadManagementHelper.GetCustomTemplates(
                Server.MapPath("~/includes/templates/custom/"), new[] { "misc", "modals" });
            LeadManagementHelper.CustomViewsCollection = LeadManagementHelper.GetCustomTemplates(
                Server.MapPath("~/includes/js/views/custom/"));
            LeadManagementHelper.FileServiceUrl = HttpContext.Current.IsDebuggingEnabled
                ? "http://localhost:9411"
                : _enviromentVariablesBL.GetEnvironmentVariableAsync("FileServiceUrl").Result;
            LeadManagementHelper.ChartingServiceUrl = _enviromentVariablesBL.GetEnvironmentVariableAsync("ChartingServiceUrl").Result;
            LeadManagementHelper.AdminV4SSOUrl = _enviromentVariablesBL.GetEnvironmentVariableAsync("AdminV4SSOUrl").Result;
            LeadManagementHelper.IsDebugEnabled = HttpContext.Current.IsDebuggingEnabled;

            try
            {
                LeadManagementHelper.GoogleSyncConfiguration =
                    (OAuthSyncConfiguration)LeadManagementHelper.Deserialize(
                        _enviromentVariablesBL.GetEnvironmentVariableAsync("GoogleSyncConfiguration").Result,
                        typeof(OAuthSyncConfiguration));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("GoogleSyncConfiguration Deserialization error", ex));
            }

            try
            {
                LeadManagementHelper.Office365SyncConfiguration =
                    (OAuthSyncConfiguration)LeadManagementHelper.Deserialize(
                        _enviromentVariablesBL.GetEnvironmentVariableAsync("Office365SyncConfiguration").Result,
                        typeof(OAuthSyncConfiguration));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Office365SyncConfiguration Deserialization error", ex));
            }

            try
            {
                LeadManagementHelper.BuySideSSOConfiguration =
                    (OAuthSyncConfiguration)LeadManagementHelper.Deserialize(
                        _enviromentVariablesBL.GetEnvironmentVariableAsync("BuySideSSOConfiguration").Result,
                        typeof(OAuthSyncConfiguration));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Buyside SSO Configuration Deserialization error", ex));
            }

            //enable TLS support
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls |
                                                    SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            //SET UseInsecureHashAlgorithms - rebuild gabriels.cert.pfx
            AppContext.SetSwitch("Switch.System.Security.Cryptography.Xml.UseInsecureHashAlgorithms", true);
            AppContext.SetSwitch("Switch.System.Security.Cryptography.Pkcs.UseInsecureHashAlgorithms", true);
        }

        void Application_End(object sender, EventArgs e)
        {
            //  Code that runs on application shutdown
        }

        void Application_Error(object sender, EventArgs e)
        {
            // Code that runs when an unhandled error occurs
            var error = Server.GetLastError();

            if (error == null)
            {
                return;
            }

            if (!IsAllowedException(error))
            {
                ExceptionLogger.LogException(new CRMException(error));
            }

            // handle cryptographic exception due to cookie machine key difference
            if (error is CryptographicException)
            {
                // sign out user
                FederatedAuthentication.SessionAuthenticationModule.SignOut();
                Server.ClearError();
            }
        }

        private static bool IsAllowedException(Exception exception)
        {

            return exception == null ||
                   exception is ThreadAbortException ||
                   (exception is HttpException && exception.Message.Contains("Cannot redirect after HTTP headers have been sent"));
        }

        void Session_Start(object sender, EventArgs e)
        {
            // Code that runs when a new session is started
        }

        void Session_End(object sender, EventArgs e)
        {
            // Code that runs when a session ends. 
            // Note: The Session_End event is raised only when the session state mode
            // is set to InProc in the Web.config file. If session mode is set to StateServer 
            // or SQLServer, the event is not raised.
        }

        public IContainerProvider ContainerProvider => Container.ContainerProvider;
    }
}